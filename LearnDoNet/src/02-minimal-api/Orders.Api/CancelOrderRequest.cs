using System.ComponentModel.DataAnnotations;

namespace Orders.Api;

public sealed record CancelOrderRequest(
    [property: Required(ErrorMessage = "Reason is required.")]
    [property: StringLength(200, MinimumLength = 1, ErrorMessage = "Reason is required.")]
    string Reason);

public static class OrderStatuses
{
    public const string Submitted = "submitted";

    public const string Cancelled = "cancelled";

    public const string Shipped = "shipped";

    public const string Draft = "draft";

    public static bool TryNormalize(string value, out string status)
    {
        status = value.Trim().ToLowerInvariant();
        if (status is Submitted or Cancelled or Shipped)
        {
            return true;
        }

        status = "";
        return false;
    }
}
