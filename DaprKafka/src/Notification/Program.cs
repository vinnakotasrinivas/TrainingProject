using Dapr;
using DaprKafka.Contracts;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseCloudEvents();
app.MapSubscribeHandler();

app.MapGet("/", () => Results.Text(
    "Notification is running. Watch this process console for confirmation messages."));

app.MapPost("/orders", (OrderSubmitted order, ILogger<Program> logger) =>
{
    logger.LogInformation(
        "Confirmation for order {OrderId}: customer {CustomerId} bought {Quantity} x {Sku}",
        order.OrderId, order.CustomerId, order.Quantity, order.Sku);

    return Results.Ok();
}).WithTopic(Topics.PubSub, Topics.Orders);

app.Logger.LogInformation("Notification is up. Dapr will POST orders to /orders.");
app.Run();
