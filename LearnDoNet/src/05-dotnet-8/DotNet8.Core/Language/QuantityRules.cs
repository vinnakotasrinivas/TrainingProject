namespace DotNet8.Language;

public delegate bool AtLeastCheck(int quantity, int minimum = 1);

public static class QuantityRules
{
    /// <summary>
    /// C# 12 lets a lambda parameter have a default. The delegate declares the
    /// same default, so a caller can omit <c>minimum</c>.
    /// </summary>
    public static readonly AtLeastCheck AtLeast =
        (int quantity, int minimum = 1) => quantity >= minimum;
}
