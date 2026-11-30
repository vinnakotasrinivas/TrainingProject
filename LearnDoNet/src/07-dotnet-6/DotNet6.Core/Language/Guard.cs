using System.Runtime.CompilerServices;

namespace DotNet6.Language;

public static class Guard
{
    /// <summary>
    /// C# 10 <see cref="CallerArgumentExpressionAttribute"/>. When the value is
    /// blank, the exception names the argument the caller wrote, such as
    /// <c>sku</c>, without the caller passing that name.
    /// </summary>
    public static string Require(
        string? value,
        [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{expression} is required.");
        }

        return value.Trim();
    }
}
