namespace DotNet11.Core.Platform;

public static class Catalog
{
    /// <summary>
    /// C# 15 collection-expression arguments. <c>with(...)</c> is the first
    /// element and is passed to the <see cref="HashSet{T}"/> constructor.
    /// The comparer makes lookup ignore case, so duplicate addresses collapse.
    /// </summary>
    public static HashSet<string> NormalizeEmails(IEnumerable<string> emails) =>
        [with(StringComparer.OrdinalIgnoreCase), ..emails];
}
