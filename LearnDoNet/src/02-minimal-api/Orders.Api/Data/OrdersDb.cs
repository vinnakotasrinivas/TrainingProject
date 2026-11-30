using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Orders.Api;

public sealed class OrdersDb(DbContextOptions<OrdersDb> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<PersistedOrder> Orders => Set<PersistedOrder>();

    public DbSet<PersistedCustomer> Customers => Set<PersistedCustomer>();

    public static void DeleteDatabase(string connectionString)
    {
        var source = new SqlConnectionStringBuilder(connectionString);
        string database = source.InitialCatalog;
        if (string.IsNullOrWhiteSpace(database))
        {
            return;
        }

        source.InitialCatalog = "master";
        using var connection = new SqlConnection(source.ConnectionString);
        connection.Open();
        using SqlCommand command = connection.CreateCommand();
        command.CommandText =
            """
            IF DB_ID(@name) IS NULL
                RETURN;
            DECLARE @kill nvarchar(max) =
                N'ALTER DATABASE ' + QUOTENAME(@name) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; ' +
                N'DROP DATABASE ' + QUOTENAME(@name) + N';';
            EXEC(@kill);
            """;
        command.Parameters.Add(new SqlParameter("@name", database));
        command.ExecuteNonQuery();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PersistedOrder>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Id).HasMaxLength(80);
            entity.Property(order => order.CustomerId).HasMaxLength(80).IsRequired();
            entity.Property(order => order.Sku).HasMaxLength(40).IsRequired();
            entity.Property(order => order.Status).HasMaxLength(20).IsRequired();
            entity.Property(order => order.CancelReason).HasMaxLength(200);
            entity.Property(order => order.TrackingNumber).HasMaxLength(40);
            entity.HasIndex(order => order.Sku);
            entity.HasOne<PersistedCustomer>()
                .WithMany()
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PersistedCustomer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.Id).HasMaxLength(80);
            entity.Property(customer => customer.Name).HasMaxLength(80).IsRequired();
            entity.Property(customer => customer.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(customer => customer.Email).IsUnique();
        });
    }
}
