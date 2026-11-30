namespace RSSFeedReader.Api.Subscriptions;

public sealed class SubscriptionStore
{
    private readonly Lock _gate = new();
    private readonly List<string> _addresses = [];

    public IReadOnlyList<string> Add(string? address)
    {
        lock (_gate)
        {
            if (!string.IsNullOrWhiteSpace(address))
            {
                _addresses.Add(address);
            }

            return ListCore();
        }
    }

    public IReadOnlyList<string> List()
    {
        lock (_gate)
        {
            return ListCore();
        }
    }

    // Index 0 is the oldest address. New entries are appended.
    private string[] ListCore() => _addresses.ToArray();
}
