namespace DotNet6.Language;

/// <summary>
/// C# 10 parameterless constructor on a struct. <c>new SkuCode()</c> runs this
/// constructor. <c>default(SkuCode)</c> still zeroes the value and leaves
/// <see cref="Value"/> null.
/// </summary>
public struct SkuCode
{
    public string? Value { get; }

    public SkuCode() => Value = "NONE";

    public SkuCode(string value) => Value = value.Trim();
}
