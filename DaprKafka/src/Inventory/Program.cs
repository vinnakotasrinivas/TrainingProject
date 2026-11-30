using Dapr;
using DaprKafka.Contracts;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var instance = Environment.GetEnvironmentVariable("INSTANCE_NAME") ?? "inventory";

// Dapr delivers a CloudEvent. This middleware unwraps it so the handler gets OrderSubmitted.
app.UseCloudEvents();

// Sidecar calls GET /dapr/subscribe on startup and reads the topics registered below.
app.MapSubscribeHandler();

app.MapGet("/", () => Results.Text(
    $"{instance} is running. It has no pages to click. Watch this process console for reserved stock."));

app.MapPost("/orders", (OrderSubmitted order, ILogger<Program> logger) =>
{
    logger.LogInformation(
        "[{Instance}] Reserved {Quantity} x {Sku} for order {OrderId} (customer {CustomerId})",
        instance, order.Quantity, order.Sku, order.OrderId, order.CustomerId);

    // 2xx tells the sidecar the message is done. Kafka can commit the offset for this consumer group.
    return Results.Ok();
}).WithTopic(Topics.PubSub, Topics.Orders);

app.Logger.LogInformation("{Instance} is up. Dapr will POST orders to /orders.", instance);
app.Run();
