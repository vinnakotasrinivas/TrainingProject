namespace Orders.Api;

/// <summary>
/// One row in the Customers table.
/// </summary>
public sealed class PersistedCustomer
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}
