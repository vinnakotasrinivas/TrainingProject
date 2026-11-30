using System.Diagnostics;

namespace DotNet11.Core.Platform;

public readonly record struct LoadReport(string Mode, string Payload, TimeSpan Elapsed);

/// <summary>
/// Two independent I/O calls. Awaiting one, then the other, adds their delays.
/// Starting both, then awaiting <see cref="Task.WhenAll{TResult}(Task{TResult}[])"/>,
/// overlaps them. Backend handlers should overlap work that does not depend
/// on the other result.
/// </summary>
public static class Dashboard
{
    public static Task<LoadReport> LoadSequentialAsync(CancellationToken cancellationToken = default) =>
        LoadAsync("sequential", concurrent: false, cancellationToken);

    public static Task<LoadReport> LoadConcurrentAsync(CancellationToken cancellationToken = default) =>
        LoadAsync("concurrent", concurrent: true, cancellationToken);

    private static async Task<LoadReport> LoadAsync(
        string mode,
        bool concurrent,
        CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();
        string payload = concurrent
            ? await LoadConcurrentPayloadAsync(cancellationToken)
            : await LoadSequentialPayloadAsync(cancellationToken);

        return new LoadReport(mode, payload, Stopwatch.GetElapsedTime(start));
    }

    private static async Task<string> LoadSequentialPayloadAsync(CancellationToken cancellationToken)
    {
        string orders = await FetchAsync("orders", cancellationToken);
        string stock = await FetchAsync("stock", cancellationToken);
        return $"{orders} | {stock}";
    }

    private static async Task<string> LoadConcurrentPayloadAsync(CancellationToken cancellationToken)
    {
        Task<string> orders = FetchAsync("orders", cancellationToken);
        Task<string> stock = FetchAsync("stock", cancellationToken);
        string[] parts = await Task.WhenAll(orders, stock);
        return string.Join(" | ", parts);
    }

    private static async Task<string> FetchAsync(string name, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(200), cancellationToken);
        return name;
    }
}
