namespace Orders.Api;

/// <summary>
/// One row in the Orders table. This is the persistence shape.
/// The HTTP response is <see cref="OrderResponse"/>.
/// </summary>
public sealed class PersistedOrder
{
    public string Id { get; set; } = "";

    public string CustomerId { get; set; } = "";

    public string Sku { get; set; } = "";

    public int Quantity { get; set; }

    public DateTimeOffset PlacedAt { get; set; }

    public string Status { get; set; } = OrderStatuses.Submitted;

    public string? CancelReason { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public string? TrackingNumber { get; set; }

    public DateTimeOffset? ShippedAt { get; set; }
}
