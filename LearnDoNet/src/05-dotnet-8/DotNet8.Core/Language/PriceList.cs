namespace DotNet8.Language;

public readonly record struct Money(decimal Amount);

public static class PriceList
{
    /// <summary>
    /// C# 12 <c>ref readonly</c> passes the struct without copying it and
    /// without letting this method change the caller's value. Callers pass it
    /// with <c>in</c>.
    /// </summary>
    public static decimal Total(ref readonly Money left, ref readonly Money right) =>
        left.Amount + right.Amount;

    public static decimal TotalOf(Money left, Money right) => Total(in left, in right);
}
