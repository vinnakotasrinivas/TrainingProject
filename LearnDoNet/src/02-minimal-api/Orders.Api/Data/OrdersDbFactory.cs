using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Orders.Api;

/// <summary>
/// Used by <c>dotnet ef</c> so it can build the model without starting the web host.
/// </summary>
public sealed class OrdersDbFactory : IDesignTimeDbContextFactory<OrdersDb>
{
    public OrdersDb CreateDbContext(string[] args)
    {
        DbContextOptions<OrdersDb> options = new DbContextOptionsBuilder<OrdersDb>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Orders;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new OrdersDb(options);
    }
}
