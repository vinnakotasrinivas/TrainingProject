namespace DotNet7.Language;

public static class Labels
{
    /// <summary>
    /// C# 11 UTF-8 literal. <c>"WID-1"u8</c> is the bytes of that text, not a
    /// new <see cref="string"/>.
    /// </summary>
    public static ReadOnlySpan<byte> Wid1() => "WID-1"u8;
}
