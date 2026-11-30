namespace DotNet10.Orders;

/// <summary>
/// A placed order. <c>record</c> gives value equality and a useful <c>ToString</c>.
/// </summary>
public sealed record Order(string Id, string Sku, int Quantity);