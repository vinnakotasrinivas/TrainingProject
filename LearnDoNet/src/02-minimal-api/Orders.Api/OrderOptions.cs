namespace Orders.Api;

/// <summary>
/// Bound from the <c>Orders</c> section of configuration.
/// Property names match the JSON names, ignoring case.
/// </summary>
public sealed class OrderOptions
{
    public const string SectionName = "Orders";

    public string IdPrefix { get; set; } = "ord";

    public int MaxQuantity { get; set; } = 100;
}
