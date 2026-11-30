using System.ComponentModel.DataAnnotations;

namespace Orders.Api;

public sealed record ShipOrderRequest(
    [property: Required(ErrorMessage = "Tracking number is required.")]
    [property: StringLength(40, MinimumLength = 1, ErrorMessage = "Tracking number must be 1 to 40 characters.")]
    string TrackingNumber);
