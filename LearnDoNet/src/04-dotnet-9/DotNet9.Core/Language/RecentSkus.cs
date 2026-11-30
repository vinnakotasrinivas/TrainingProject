namespace DotNet9.Language;

public sealed class RecentSkus
{
    public string[] Items { get; set; } = ["", "", ""];

    /// <summary>
    /// C# 13 lets an object initializer use <c>^</c>, an index from the end.
    /// <c>[^1]</c> is the last slot. The initializer fills the existing array.
    /// </summary>
    public static RecentSkus WithLast(string sku) =>
        new()
        {
            Items =
            {
                [^1] = sku,
            },
        };
}
