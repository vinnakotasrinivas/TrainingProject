namespace DotNet8.Language;

/// <summary>
/// C# 12 primary constructor. The parameters <paramref name="sku"/> and
/// <paramref name="quantity"/> are in scope for the whole class. The properties
/// store them so later code does not capture the parameters by accident.
/// </summary>
public sealed class PlacedOrder(string sku, int quantity)
{
    public string Sku { get; } = sku.Trim();

    public int Quantity { get; } = quantity;
}
