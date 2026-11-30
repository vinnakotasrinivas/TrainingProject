using DotNet11.Core.Orders;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Orders.Api;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", Place)
            .WithName("PlaceOrder")
            .WithSummary("Accept an order for an existing customer when the SKU and quantity are valid.")
            .RequireAuthorization("Clerk");

        app.MapGet("/orders/{id}", Get)
            .WithName("GetOrder")
            .WithSummary("Read an order that was saved earlier.")
            .RequireAuthorization()
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapPost("/orders/{id}/cancel", Cancel)
            .WithName("CancelOrder")
            .WithSummary("Cancel a submitted order. The row stays, with status cancelled.")
            .RequireAuthorization("Clerk")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<OrderError>(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapPost("/orders/{id}/ship", Ship)
            .WithName("ShipOrder")
            .WithSummary("Ship a submitted order and store its tracking number.")
            .RequireAuthorization("Clerk")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces<OrderError>(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    // The framework fills request from the JSON body and orders from the container.
    // PlaceOutcome is either an OrderResponse or an OrderError: 201 or 400.
    private static async Task<Results<Created<OrderResponse>, BadRequest<OrderError>>> Place(
        [FromBody] PlaceOrderRequest request,
        [FromServices] IOrderService orders,
        CancellationToken cancellationToken)
    {
        PlaceOutcome outcome = await orders.PlaceAsync(
            request.CustomerId,
            request.Sku,
            request.Quantity,
            cancellationToken);
        return outcome switch
        {
            OrderResponse order => TypedResults.Created($"/orders/{order.Id}", order),
            OrderError error => TypedResults.BadRequest(error),
        };
    }

    private static async Task<Results<Ok<OrderResponse>, ProblemHttpResult>> Get(
        string id,
        [FromServices] IOrderService orders,
        CancellationToken cancellationToken)
    {
        OrderResponse? order = await orders.FindAsync(id, cancellationToken);
        if (order is null)
        {
            return TypedResults.Problem(
                title: "Order not found",
                detail: $"No order has id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(order);
    }

    private static async Task<Results<Ok<OrderResponse>, BadRequest<OrderError>, ProblemHttpResult>> Cancel(
        string id,
        [FromBody] CancelOrderRequest request,
        [FromServices] IOrderService orders,
        CancellationToken cancellationToken)
    {
        PlaceOutcome? outcome = await orders.CancelAsync(id, request.Reason, cancellationToken);
        if (outcome is null)
        {
            return TypedResults.Problem(
                title: "Order not found",
                detail: $"No order has id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return outcome switch
        {
            OrderResponse order => TypedResults.Ok(order),
            OrderError error => TypedResults.BadRequest(error),
        };
    }

    private static async Task<Results<Ok<OrderResponse>, BadRequest<OrderError>, ProblemHttpResult>> Ship(
        string id,
        [FromBody] ShipOrderRequest request,
        [FromServices] IOrderService orders,
        CancellationToken cancellationToken)
    {
        PlaceOutcome? outcome = await orders.ShipAsync(id, request.TrackingNumber, cancellationToken);
        if (outcome is null)
        {
            return TypedResults.Problem(
                title: "Order not found",
                detail: $"No order has id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return outcome switch
        {
            OrderResponse order => TypedResults.Ok(order),
            OrderError error => TypedResults.BadRequest(error),
        };
    }
}
