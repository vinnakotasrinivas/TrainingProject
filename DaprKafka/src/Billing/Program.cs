using Dapr;
using DaprKafka.Contracts;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseCloudEvents();
app.MapSubscribeHandler();

app.MapGet("/", () => Results.Text(
    "Billing is running. SKU POISON is rejected, retried, then written to orders-deadletter. Watch this console."));

app.MapPost("/orders", (OrderSubmitted order, ILogger<Program> logger) =>
{
    if (order.Sku.Equals("POISON", StringComparison.OrdinalIgnoreCase))
    {
        logger.LogWarning(
            "Billing rejected order {OrderId}. HTTP 500 asks Dapr to retry, then dead-letter the message.",
            order.OrderId);
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }

    logger.LogInformation(
        "Charged {Amount} for order {OrderId} (customer {CustomerId})",
        order.Amount, order.OrderId, order.CustomerId);
    return Results.Ok();
}).WithTopic(new TopicOptions
{
    PubsubName = Topics.PubSub,
    Name = Topics.Orders,
    DeadLetterTopic = Topics.OrdersDeadLetter
});

app.MapPost("/deadletter", (OrderSubmitted order, ILogger<Program> logger) =>
{
    logger.LogError(
        "Dead letter: order {OrderId} sku {Sku} amount {Amount} was not billed. Investigate this order.",
        order.OrderId, order.Sku, order.Amount);
    return Results.Ok();
}).WithTopic(Topics.PubSub, Topics.OrdersDeadLetter);

app.Logger.LogInformation("Billing is up. Live orders hit /orders. Exhausted failures hit /deadletter.");
app.Run();
