namespace DotNet6.Language;

public sealed record OrderLine(string Sku, int Quantity);

public sealed record Ticket(OrderLine Line);

public static class Tickets
{
    /// <summary>
    /// C# 10 extended property pattern. <c>Line.Sku</c> reaches a nested member
    /// without a second pair of braces.
    /// </summary>
    public static string Describe(Ticket ticket) => ticket switch
    {
        { Line.Quantity: 0 } => "empty",
        { Line.Sku: "WID-1" } => "widget",
        _ => "other",
    };
}
