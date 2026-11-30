namespace DotNet9.Language;

public static class OrderCounter
{
    /// <summary>
    /// C# 13 recognizes <see cref="Lock"/>. <c>lock (Gate)</c> calls
    /// <see cref="Lock.EnterScope"/> instead of <see cref="Monitor.Enter(object)"/>.
    /// </summary>
    private static readonly Lock Gate = new();

    private static int count;

    public static int Next()
    {
        lock (Gate)
        {
            count++;
            return count;
        }
    }
}
