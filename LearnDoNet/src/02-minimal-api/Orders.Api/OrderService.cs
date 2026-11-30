using DotNet11.Core.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Orders.Api;

public interface IOrderService
{
    Task<PlaceOutcome> PlaceAsync(string customerId, string sku, int quantity, CancellationToken cancellationToken);

    Task<OrderResponse?> FindAsync(string id, CancellationToken cancellationToken);

    Task<OrderPage> ListByCustomerAsync(
        string customerId,
        int page,
        int pageSize,
        string? sku,
        string? status,
        CancellationToken cancellationToken);

    Task<PlaceOutcome?> CancelAsync(string id, string reason, CancellationToken cancellationToken);

    Task<PlaceOutcome?> ShipAsync(string id, string trackingNumber, CancellationToken cancellationToken);
}

/// <summary>
/// One instance per HTTP request, same lifetime as <see cref="OrdersDb"/>.
/// </summary>
public sealed class OrderService(OrdersDb database, IOptions<OrderOptions> options) : IOrderService
{
    private readonly OrderOptions _options = options.Value;

    public async Task<PlaceOutcome> PlaceAsync(
        string customerId,
        string sku,
        int quantity,
        CancellationToken cancellationToken)
    {
        bool customerExists = await database.Customers
            .AnyAsync(customer => customer.Id == customerId, cancellationToken);
        if (!customerExists)
        {
            return new OrderError("customer", $"No customer has id '{customerId}'.");
        }

        switch (OrderPlacement.Place(sku, quantity, _options.IdPrefix))
        {
            case OrderError error:
                return error;
            case Order order when order.Quantity > _options.MaxQuantity:
                return new OrderError(
                    "quantity",
                    $"Quantity cannot exceed {_options.MaxQuantity}.");
            case Order order:
                var stored = new PersistedOrder
                {
                    Id = $"{_options.IdPrefix}-{Guid.NewGuid():N}",
                    CustomerId = customerId,
                    Sku = order.Sku,
                    Quantity = order.Quantity,
                    PlacedAt = DateTimeOffset.UtcNow,
                    Status = OrderStatuses.Submitted,
                };
                database.Orders.Add(stored);
                await database.SaveChangesAsync(cancellationToken);
                return ToResponse(stored);
            default:
                throw new InvalidOperationException("Order placement returned an empty result.");
        }
    }

    public async Task<OrderResponse?> FindAsync(string id, CancellationToken cancellationToken)
    {
        PersistedOrder? stored = await database.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

        return stored is null ? null : ToResponse(stored);
    }

    public async Task<OrderPage> ListByCustomerAsync(
        string customerId,
        int page,
        int pageSize,
        string? sku,
        string? status,
        CancellationToken cancellationToken)
    {
        IQueryable<PersistedOrder> matches = database.Orders
            .AsNoTracking()
            .Where(order => order.CustomerId == customerId);
        if (sku is not null)
        {
            matches = matches.Where(order => order.Sku == sku);
        }

        if (status is not null)
        {
            matches = matches.Where(order => order.Status == status);
        }

        int total = await matches.CountAsync(cancellationToken);
        OrderResponse[] items = await matches
            .OrderBy(order => order.PlacedAt)
            .ThenBy(order => order.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(order => new OrderResponse(
                order.Id,
                order.CustomerId,
                order.Sku,
                order.Quantity,
                order.PlacedAt,
                order.Status,
                order.CancelReason,
                order.CancelledAt,
                order.TrackingNumber,
                order.ShippedAt))
            .ToArrayAsync(cancellationToken);

        return new OrderPage(items, page, pageSize, total, sku, status);
    }

    public async Task<PlaceOutcome?> CancelAsync(string id, string reason, CancellationToken cancellationToken)
    {
        PersistedOrder? stored = await database.Orders
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
        if (stored is null)
        {
            return null;
        }

        switch (OrderLifecycle.Cancel(ToDomainStatus(stored), reason))
        {
            case OrderError error when error.Code == OrderStatuses.Cancelled:
                return new OrderError(error.Code, $"Order '{stored.Id}' is already cancelled.");
            case OrderError error when error.Code == OrderStatuses.Shipped:
                return new OrderError(error.Code, $"Order '{stored.Id}' has shipped and cannot be cancelled.");
            case OrderError error:
                return error;
            case Cancelled cancelled:
                stored.Status = OrderStatuses.Cancelled;
                stored.CancelReason = cancelled.Reason;
                stored.CancelledAt = DateTimeOffset.UtcNow;
                await database.SaveChangesAsync(cancellationToken);
                return ToResponse(stored);
            default:
                throw new InvalidOperationException("Cancel returned an empty result.");
        }
    }

    public async Task<PlaceOutcome?> ShipAsync(string id, string trackingNumber, CancellationToken cancellationToken)
    {
        PersistedOrder? stored = await database.Orders
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
        if (stored is null)
        {
            return null;
        }

        switch (OrderLifecycle.Ship(ToDomainStatus(stored), trackingNumber))
        {
            case OrderError error when error.Code == OrderStatuses.Shipped:
                return new OrderError(error.Code, $"Order '{stored.Id}' is already shipped.");
            case OrderError error when error.Code == OrderStatuses.Cancelled:
                return new OrderError(error.Code, $"Order '{stored.Id}' is cancelled and cannot be shipped.");
            case OrderError error:
                return error;
            case Shipped shipped:
                stored.Status = OrderStatuses.Shipped;
                stored.TrackingNumber = shipped.TrackingNumber;
                stored.ShippedAt = DateTimeOffset.UtcNow;
                await database.SaveChangesAsync(cancellationToken);
                return ToResponse(stored);
            default:
                throw new InvalidOperationException("Ship returned an empty result.");
        }
    }

    private static OrderStatus ToDomainStatus(PersistedOrder stored) => stored.Status switch
    {
        OrderStatuses.Cancelled => new Cancelled(stored.CancelReason ?? ""),
        OrderStatuses.Shipped => new Shipped(stored.TrackingNumber ?? ""),
        OrderStatuses.Draft => new Draft(),
        OrderStatuses.Submitted => new Submitted(stored.PlacedAt),
        _ => throw new InvalidOperationException($"Order '{stored.Id}' has unknown status '{stored.Status}'."),
    };

    private static OrderResponse ToResponse(PersistedOrder stored) =>
        new(
            stored.Id,
            stored.CustomerId,
            stored.Sku,
            stored.Quantity,
            stored.PlacedAt,
            stored.Status,
            stored.CancelReason,
            stored.CancelledAt,
            stored.TrackingNumber,
            stored.ShippedAt);
}
