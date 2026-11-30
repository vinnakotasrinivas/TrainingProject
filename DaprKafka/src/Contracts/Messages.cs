namespace DaprKafka.Contracts;

/// <summary>
/// Names shared by every sample. The pub/sub name matches metadata.name in components/kafka-pubsub.yaml.
/// </summary>
public static class Topics
{
    public const string PubSub = "kafka-pubsub";
    public const string Orders = "orders";
    public const string OrdersDeadLetter = "orders-deadletter";
}

public sealed record PlaceOrderRequest(string CustomerId, string Sku, int Quantity, decimal Amount);

public sealed record OrderSubmitted(
    string OrderId,
    string CustomerId,
    string Sku,
    int Quantity,
    decimal Amount,
    DateTimeOffset SubmittedAt);
