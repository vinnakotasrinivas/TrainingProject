namespace DotNet9.Language;

public static class SkuList
{
    /// <summary>
    /// C# 13 <c>params</c> collection. The parameter is a
    /// <see cref="ReadOnlySpan{T}"/>, not a <c>string[]</c>. A call such as
    /// <c>Join("WID-1", "WID-2")</c> does not allocate an array for the argument list.
    /// </summary>
    public static string Join(params ReadOnlySpan<string?> skus) =>
        string.Join(", ", skus);
}
