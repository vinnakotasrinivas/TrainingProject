using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Orders.Api;

public interface ICustomerService
{
    Task<CreateCustomerOutcome> CreateAsync(string name, string email, CancellationToken cancellationToken);

    Task<CustomerResponse?> FindAsync(string id, CancellationToken cancellationToken);
}

public sealed class CustomerService(OrdersDb database) : ICustomerService
{
    public async Task<CreateCustomerOutcome> CreateAsync(
        string name,
        string email,
        CancellationToken cancellationToken)
    {
        string storedEmail = email.Trim().ToLowerInvariant();
        bool taken = await database.Customers
            .AnyAsync(customer => customer.Email == storedEmail, cancellationToken);
        if (taken)
        {
            return EmailTaken();
        }

        var stored = new PersistedCustomer
        {
            Id = $"cus-{Guid.NewGuid():N}",
            Name = name.Trim(),
            Email = storedEmail,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        database.Customers.Add(stored);

        try
        {
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateEmail(exception))
        {
            return EmailTaken();
        }

        return ToResponse(stored);
    }

    public async Task<CustomerResponse?> FindAsync(string id, CancellationToken cancellationToken)
    {
        PersistedCustomer? stored = await database.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);

        return stored is null ? null : ToResponse(stored);
    }

    private static CustomerError EmailTaken() =>
        new("email-taken", "A customer with this email already exists.");

    private static bool IsDuplicateEmail(DbUpdateException exception) =>
        exception.InnerException is SqlException sql && sql.Number is 2601 or 2627;

    private static CustomerResponse ToResponse(PersistedCustomer stored) =>
        new(stored.Id, stored.Name, stored.Email, stored.CreatedAt);
}
