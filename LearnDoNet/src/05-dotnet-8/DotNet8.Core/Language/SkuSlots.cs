using System.Runtime.CompilerServices;

namespace DotNet8.Language;

/// <summary>
/// C# 12 inline array. Three slots live inside the struct. There is no separate
/// <c>string[]</c> allocation. Index it like an array.
/// </summary>
[InlineArray(3)]
public struct SkuSlots
{
    private string _element0;

    public static SkuSlots Three(string first, string second, string third)
    {
        SkuSlots slots = default;
        slots[0] = first;
        slots[1] = second;
        slots[2] = third;
        return slots;
    }
}
