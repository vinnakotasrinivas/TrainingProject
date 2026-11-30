namespace DotNet10.Language;

public static class TypeNames
{
    /// <summary>
    /// C# 14 lets <c>nameof</c> take an unbound generic, so the name does not
    /// depend on a type argument.
    /// </summary>
    public static string ListName => nameof(List<>);
}
