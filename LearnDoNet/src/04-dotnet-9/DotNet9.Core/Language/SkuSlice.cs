namespace DotNet9.Language;

public interface IHaveLength
{
    int Length { get; }
}

/// <summary>
/// C# 13 lets a <c>ref struct</c> implement an interface. It still cannot be boxed,
/// so a method accepts it through a generic constraint that <c>allows ref struct</c>.
/// </summary>
public readonly ref struct SkuSlice : IHaveLength
{
    private readonly ReadOnlySpan<char> text;

    public SkuSlice(ReadOnlySpan<char> text) => this.text = text;

    public int Length => text.Length;
}

public static class SpanPass
{
    public static int LengthOf(ReadOnlySpan<char> text) => Measure(new SkuSlice(text));

    private static int Measure<T>(T value)
        where T : IHaveLength, allows ref struct => value.Length;
}
