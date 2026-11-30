using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Orders.Api;

var builder = WebApplication.CreateBuilder(args);

// Serves GET /openapi/v1.json. On net11.0 the document is OpenAPI 3.2.
builder.Services.AddOpenApi();

// Checks DataAnnotations on request bodies before the endpoint handler runs.
builder.Services.AddValidation();

// Bind the Orders section, reject it at startup when the values are unusable,
// and hand every request its own OrderService.
builder.Services.AddOptions<OrderOptions>()
    .Bind(builder.Configuration.GetSection(OrderOptions.SectionName))
    .Validate(static options => !string.IsNullOrWhiteSpace(options.IdPrefix), "Orders:IdPrefix is required.")
    .Validate(static options => options.MaxQuantity > 0, "Orders:MaxQuantity must be greater than zero.")
    .ValidateOnStart();

builder.Services.AddOptions<AuthOptions>()
    .Bind(builder.Configuration.GetSection(AuthOptions.SectionName))
    .Validate(static options => options.SigningKey.Length >= 32, "Auth:SigningKey must be at least 32 characters.")
    .Validate(static options => options.SeedUsers.Length > 0, "Auth:SeedUsers must contain at least one user.")
    .Validate(
        static options => options.SeedUsers.All(user =>
            !string.IsNullOrWhiteSpace(user.Username) && !string.IsNullOrWhiteSpace(user.Password)),
        "Each Auth:SeedUsers entry needs a username and password.")
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<AuthOptions>>((jwt, authOptions) =>
    {
        AuthOptions auth = authOptions.Value;
        jwt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = auth.Issuer,
            ValidateAudience = true,
            ValidAudience = auth.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Clerk", policy => policy.RequireRole("clerk"));
});
builder.Services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

string connectionString = builder.Configuration.GetConnectionString("Orders")
    ?? throw new InvalidOperationException("ConnectionStrings:Orders is required.");
builder.Services.AddDbContext<OrdersDb>(options => options.UseSqlServer(connectionString));
builder.Services.AddIdentityCore<AppUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<OrdersDb>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// This learning host applies migrations on startup. A deployed service usually
// runs them as a separate release step.
await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    OrdersDb database = scope.ServiceProvider.GetRequiredService<OrdersDb>();
    await database.Database.MigrateAsync();
    await IdentitySeed.EnsureUsersAsync(scope.ServiceProvider);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapLogin();
app.MapOrders();
app.MapCustomers();

app.Run();

// The test project hosts this assembly. The generated entry point is internal
// unless this partial declaration makes Program public.
public partial class Program;
