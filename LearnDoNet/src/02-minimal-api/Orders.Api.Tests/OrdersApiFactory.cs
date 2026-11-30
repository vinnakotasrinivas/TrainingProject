using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Orders.Api.Tests;

public sealed class OrdersApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString =
        $"Server=(localdb)\\MSSQLLocalDB;Database=OrdersTests_{Guid.NewGuid():N};Trusted_Connection=True;TrustServerCertificate=True";
    private Action<IWebHostBuilder>? _configure;
    private int _dropped;

    public OrdersApiFactory Configure(Action<IWebHostBuilder> configure)
    {
        _configure = configure;
        return this;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Orders", _connectionString);
        _configure?.Invoke(builder);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DropDatabase();
        }

        base.Dispose(disposing);
    }

    public override async ValueTask DisposeAsync()
    {
        DropDatabase();
        await base.DisposeAsync();
    }

    private void DropDatabase()
    {
        if (Interlocked.Exchange(ref _dropped, 1) == 1)
        {
            return;
        }

        OrdersDb.DeleteDatabase(_connectionString);
    }
}
