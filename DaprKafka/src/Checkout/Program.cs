using Dapr;
using Dapr.Client;
using DaprKafka.Contracts;
using Grpc.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDaprClient();

var app = builder.Build();

app.MapGet("/", () => Results.Content(HomePage.Html, "text/html"));

app.MapPost("/orders", async (
    PlaceOrderRequest request,
    DaprClient dapr,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.CustomerId) ||
        string.IsNullOrWhiteSpace(request.Sku) ||
        request.Quantity <= 0 ||
        request.Amount < 0)
    {
        return Results.BadRequest(new
        {
            error = "customerId, sku, a positive quantity, and a non-negative amount are required."
        });
    }

    var order = new OrderSubmitted(
        OrderId: Guid.NewGuid().ToString("N"),
        CustomerId: request.CustomerId.Trim(),
        Sku: request.Sku.Trim(),
        Quantity: request.Quantity,
        Amount: request.Amount,
        SubmittedAt: DateTimeOffset.UtcNow);

    // Kafka metadata, forwarded by Dapr. Orders for one customer hash to the same partition,
    // so that customer's sequence stays in order while other customers run in parallel.
    var metadata = new Dictionary<string, string>
    {
        ["partitionKey"] = order.CustomerId
    };

    try
    {
        await dapr.PublishEventAsync(Topics.PubSub, Topics.Orders, order, metadata, cancellationToken);
    }
    catch (Exception ex) when (ex is DaprException or RpcException)
    {
        logger.LogError(ex, "Publish failed for customer {CustomerId}", order.CustomerId);
        return Results.Problem(
            title: "Could not reach the Dapr sidecar",
            detail: "Start this app with scripts/run-checkout.ps1 so a sidecar is listening. " + ex.Message,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    logger.LogInformation(
        "Published order {OrderId} for {CustomerId} to {PubSub}/{Topic}",
        order.OrderId, order.CustomerId, Topics.PubSub, Topics.Orders);

    return Results.Accepted($"/orders/{order.OrderId}", order);
});

app.Run();
