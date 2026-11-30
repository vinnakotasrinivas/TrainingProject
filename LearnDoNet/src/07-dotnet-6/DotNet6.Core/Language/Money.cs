namespace DotNet6.Language;

/// <summary>
/// C# 10 record struct. <c>with</c> copies the struct and changes one value.
/// A record struct compares by its values.
/// </summary>
public readonly record struct Money(decimal Amount)
{
    public Money Add(Money other) => this with { Amount = Amount + other.Amount };
}
