using DotNet11.Core.Orders;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Orders.Api;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomers(this IEndpointRouteBuilder app)
    {
        app.MapPost("/customers", Create)
            .WithName("CreateCustomer")
            .WithSummary("Save a customer when the name and email are valid.")
            .RequireAuthorization("Clerk");

        app.MapGet("/customers/{id}", Get)
            .WithName("GetCustomer")
            .WithSummary("Read a customer that was saved earlier.")
            .RequireAuthorization()
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet("/customers/{id}/orders", ListOrders)
            .WithName("ListCustomerOrders")
            .WithSummary("List one page of a customer's orders, oldest first. sku and status each narrow the page.")
            .RequireAuthorization()
            .Produces<OrderPage>(StatusCodes.Status200OK)
            .Produces<OrderError>(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Results<Created<CustomerResponse>, BadRequest<CustomerError>>> Create(
        [FromBody] CreateCustomerRequest request,
        [FromServices] ICustomerService customers,
        CancellationToken cancellationToken)
    {
        CreateCustomerOutcome outcome = await customers.CreateAsync(request.Name, request.Email, cancellationToken);
        return outcome switch
        {
            CustomerResponse customer => TypedResults.Created($"/customers/{customer.Id}", customer),
            CustomerError error => TypedResults.BadRequest(error),
        };
    }

    private static async Task<Results<Ok<CustomerResponse>, ProblemHttpResult>> Get(
        string id,
        [FromServices] ICustomerService customers,
        CancellationToken cancellationToken)
    {
        CustomerResponse? customer = await customers.FindAsync(id, cancellationToken);
        if (customer is null)
        {
            return TypedResults.Problem(
                title: "Customer not found",
                detail: $"No customer has id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(customer);
    }

    private static async Task<Results<Ok<OrderPage>, BadRequest<OrderError>, ProblemHttpResult>> ListOrders(
        string id,
        [FromServices] ICustomerService customers,
        [FromServices] IOrderService orders,
        int? page,
        int? pageSize,
        string? sku,
        string? status,
        CancellationToken cancellationToken)
    {
        int resolvedPage = page ?? OrderListLimits.DefaultPage;
        int resolvedPageSize = pageSize ?? OrderListLimits.DefaultPageSize;
        if (resolvedPage < 1)
        {
            return TypedResults.BadRequest(new OrderError("page", "Page must be at least 1."));
        }

        if (resolvedPageSize < 1 || resolvedPageSize > OrderListLimits.MaxPageSize)
        {
            return TypedResults.BadRequest(new OrderError("page-size", "Page size must be from 1 to 100."));
        }

        string? skuFilter = null;
        if (sku is not null)
        {
            skuFilter = sku.Trim();
            if (skuFilter.Length == 0)
            {
                return TypedResults.BadRequest(new OrderError("sku", "Sku is required."));
            }

            if (skuFilter.Length > OrderListLimits.MaxSkuLength)
            {
                return TypedResults.BadRequest(new OrderError("sku", "Sku must be 1 to 40 characters."));
            }
        }

        string? statusFilter = null;
        if (status is not null)
        {
            if (!OrderStatuses.TryNormalize(status, out statusFilter))
            {
                string message = status.Trim().Length == 0
                    ? "Status is required."
                    : "Status must be submitted, cancelled, or shipped.";
                return TypedResults.BadRequest(new OrderError("status", message));
            }
        }

        if (await customers.FindAsync(id, cancellationToken) is null)
        {
            return TypedResults.Problem(
                title: "Customer not found",
                detail: $"No customer has id '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        OrderPage listed = await orders.ListByCustomerAsync(
            id,
            resolvedPage,
            resolvedPageSize,
            skuFilter,
            statusFilter,
            cancellationToken);
        return TypedResults.Ok(listed);
    }
}
