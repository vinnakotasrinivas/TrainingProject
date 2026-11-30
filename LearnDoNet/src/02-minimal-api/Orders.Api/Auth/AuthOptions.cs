namespace Orders.Api;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    public string Issuer { get; set; } = "orders-api";

    public string Audience { get; set; } = "orders-api";

    public string SigningKey { get; set; } = "";

    public SeedUser[] SeedUsers { get; set; } = [];
}

public sealed class SeedUser
{
    public string Username { get; set; } = "";

    public string Password { get; set; } = "";

    public string[] Roles { get; set; } = [];
}
