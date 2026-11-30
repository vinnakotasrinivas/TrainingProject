namespace DotNet11.Core.Orders;

/// <summary>
/// A placed order. <c>record</c> gives value equality and a useful <c>ToString</c>
/// without writing them by hand. Backend code uses records for data that is
/// identified by its values.
/// </summary>
public sealed record Order(string Id, string Sku, int Quantity);
