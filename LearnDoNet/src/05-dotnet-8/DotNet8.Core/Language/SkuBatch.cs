namespace DotNet8.Language;

public static class SkuBatch
{
    /// <summary>
    /// C# 12 collection expression. <c>..</c> spreads an existing array, then
    /// one more SKU is appended. The result is a new array.
    /// </summary>
    public static string[] Append(string[] existing, string sku) => [..existing, sku];
}
