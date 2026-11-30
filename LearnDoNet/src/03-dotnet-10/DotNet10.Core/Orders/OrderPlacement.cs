namespace DotNet10.Orders;

public readonly record struct OrderError(string Code, string Message);

/// <summary>
/// Success or a known error. C# 14 has no <c>union</c> keyword, so the cases
/// are nested records. A private constructor stops other assemblies from adding
/// a case. The switch in <see cref="OrderPlacement.Describe"/> still needs a
/// discard, because the compiler does not prove the set is complete.
/// </summary>
public abstract record OrderResult
{
    private OrderResult()
    {
    }

    public sealed record Accepted(Order Value) : OrderResult;

    public sealed record Rejected(OrderError Value) : OrderResult;
}

public static class OrderPlacement
{
    public static OrderResult Place(string sku, int quantity)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return new OrderResult.Rejected(new OrderError("sku-required", "SKU is required."));
        }

        if (quantity <= 0)
        {
            return new OrderResult.Rejected(new OrderError("quantity", "Quantity must be greater than zero."));
        }

        string trimmed = sku.Trim();
        return new OrderResult.Accepted(new Order($"ord-{trimmed}", trimmed, quantity));
    }

    public static string Describe(OrderResult result) => result switch
    {
        OrderResult.Accepted(var order) => $"accepted {order.Id} for {order.Quantity} x {order.Sku}",
        OrderResult.Rejected(var error) => $"{error.Code}: {error.Message}",
        _ => throw new InvalidOperationException("Order placement returned an empty result."),
    };
}