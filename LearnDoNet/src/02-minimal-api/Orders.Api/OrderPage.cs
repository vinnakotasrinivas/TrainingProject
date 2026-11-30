namespace Orders.Api;

public sealed record OrderPage(
    OrderResponse[] Items,
    int Page,
    int PageSize,
    int Total,
    string? Sku,
    string? Status);

public static class OrderListLimits
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxSkuLength = 40;
}
