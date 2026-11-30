namespace DotNet11.Core.Orders;

/// <summary>
/// Expected failure for <see cref="OrderPlacement.Place"/>. This is not a bug.
/// It is one of the two outcomes the caller must handle.
/// </summary>
public readonly record struct OrderError(string Code, string Message);

/// <summary>
/// C# 15 union. A value is one <see cref="Order"/> or one <see cref="OrderError"/>,
/// and a switch over it must handle both. That replaces a success flag plus two
/// fields, which lets a caller read the wrong field.
/// </summary>
public union OrderResult(Order, OrderError);

public static class OrderPlacement
{
    public static OrderResult Place(string sku, int quantity, string idPrefix = "ord")
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return new OrderError("sku-required", "SKU is required.");
        }

        if (quantity <= 0)
        {
            return new OrderError("quantity", "Quantity must be greater than zero.");
        }

        string prefix = string.IsNullOrWhiteSpace(idPrefix) ? "ord" : idPrefix.Trim();
        return new Order($"{prefix}-{sku.Trim()}", sku.Trim(), quantity);
    }

    public static string Describe(OrderResult result) => result switch
    {
        Order order => $"accepted {order.Id} for {order.Quantity} x {order.Sku}",
        OrderError error => $"{error.Code}: {error.Message}",
    };
}
