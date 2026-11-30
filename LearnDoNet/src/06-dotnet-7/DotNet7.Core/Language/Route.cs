namespace DotNet7.Language;

public static class Route
{
    /// <summary>
    /// C# 11 list patterns. <c>[]</c> matches an empty array. <c>..</c> matches
    /// any number of elements in the middle.
    /// </summary>
    public static string Describe(string[] parts) => parts switch
    {
        [] => "empty",
        [string only] => only,
        [string first, .., string last] => $"{first} ... {last}",
    };
}
