namespace DotNet9.Language;

public static class Escapes
{
    /// <summary>
    /// C# 13 <c>\e</c> is the escape character, U+001B. The older spelling is <c>\u001b</c>.
    /// </summary>
    public static char Escape => '\e';
}
