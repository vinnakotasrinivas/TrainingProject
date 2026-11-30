namespace DotNet7.Language;

public static class SkuNote
{
    /// <summary>
    /// C# 11 raw string literal. <c>"""</c> keeps the line breaks, and the
    /// closing quotes set how much indentation is removed.
    /// </summary>
    public static string Format(string sku, int quantity) =>
        $"""
        SKU: {sku}
        Quantity: {quantity}
        """;
}
