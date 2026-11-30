using System.ComponentModel.DataAnnotations;

namespace Orders.Api;

/// <summary>
/// JSON body for <c>POST /orders</c>. The domain library stays free of HTTP types.
/// Annotations are checked before the handler runs. Business limits stay in the service.
/// </summary>
public sealed record PlaceOrderRequest(
    [property: Required(ErrorMessage = "CustomerId is required.")]
    [property: StringLength(80, MinimumLength = 1, ErrorMessage = "CustomerId is required.")]
    string CustomerId,
    [property: Required(ErrorMessage = "Sku is required.")]
    [property: StringLength(40, MinimumLength = 1, ErrorMessage = "Sku is required.")]
    string Sku,
    [property: Range(1, 1_000_000, ErrorMessage = "Quantity must be at least 1.")]
    int Quantity);
