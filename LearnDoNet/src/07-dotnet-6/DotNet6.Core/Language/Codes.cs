namespace DotNet6.Language;

public static class Codes
{
    private const string Prefix = "ORD";

    /// <summary>
    /// C# 10 constant interpolated string. The compiler builds <see cref="Draft"/>
    /// from <see cref="Prefix"/> at compile time. Both pieces must be constant.
    /// </summary>
    public const string Draft = $"{Prefix}-DRAFT";
}
