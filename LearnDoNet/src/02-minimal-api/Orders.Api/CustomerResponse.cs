namespace Orders.Api;

public readonly record struct CustomerError(string Code, string Message);

public sealed record CustomerResponse(string Id, string Name, string Email, DateTimeOffset CreatedAt);

public union CreateCustomerOutcome(CustomerResponse, CustomerError);
