namespace DotNet10.Language;

/// <summary>
/// C# 14 null-conditional assignment. <c>shelf?.Label = label</c> assigns when
/// <paramref name="shelf"/> has a value and does nothing when it is null.
/// </summary>
public sealed class Shelf
{
    public string? Label { get; set; }

    public static void Relabel(Shelf? shelf, string label)
    {
        shelf?.Label = label;
    }
}
