using CountedSku = (string Sku, int Quantity);

namespace DotNet8.Language;

public static class CountedSkus
{
    /// <summary>
    /// C# 12 lets a <c>using</c> alias name any type, including a tuple.
    /// <c>CountedSku</c> is <c>(string Sku, int Quantity)</c>.
    /// </summary>
    public static CountedSku Create(string sku, int quantity) => (sku.Trim(), quantity);
}
