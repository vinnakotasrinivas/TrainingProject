using DotNet11.Core.Orders;

namespace Orders.Api;

public sealed record OrderResponse(
    string Id,
    string CustomerId,
    string Sku,
    int Quantity,
    DateTimeOffset PlacedAt,
    string Status,
    string? CancelReason,
    DateTimeOffset? CancelledAt,
    string? TrackingNumber,
    DateTimeOffset? ShippedAt);

public union PlaceOutcome(OrderResponse, OrderError);
