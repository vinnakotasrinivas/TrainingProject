namespace DotNet10.Language;

/// <summary>
/// C# 14 <c>field</c> keyword. The setter trims and uppercases without a
/// hand-written backing field. <c>field</c> is that backing field.
/// </summary>
public sealed class SkuCode
{
    public required string Value
    {
        get;
        set => field = value.Trim().ToUpperInvariant();
    }
}
