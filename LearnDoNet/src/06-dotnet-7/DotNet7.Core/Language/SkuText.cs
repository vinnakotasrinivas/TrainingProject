namespace DotNet7.Language;

/// <summary>
/// C# 11 <c>file</c> type. <see cref="SkuNormalizer"/> is visible only in this
/// file. Other files call <see cref="SkuText.Show"/>.
/// </summary>
file static class SkuNormalizer
{
    public static string Upper(string sku) => sku.Trim().ToUpperInvariant();
}

public static class SkuText
{
    public static string Show(string sku) => SkuNormalizer.Upper(sku);
}
