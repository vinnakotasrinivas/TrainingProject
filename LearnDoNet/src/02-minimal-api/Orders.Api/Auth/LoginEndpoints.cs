using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Orders.Api;

public sealed record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt);

public static class LoginEndpoints
{
    public static IEndpointRouteBuilder MapLogin(this IEndpointRouteBuilder app)
    {
        app.MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("Check the password hash and return a bearer token.")
            .AllowAnonymous();

        return app;
    }

    private static async Task<Results<Ok<LoginResponse>, UnauthorizedHttpResult>> Login(
        [FromBody] LoginRequest request,
        [FromServices] UserManager<AppUser> users,
        [FromServices] ITokenIssuer tokens)
    {
        AppUser? user = await users.FindByNameAsync(request.Username);
        if (user is null || !await users.CheckPasswordAsync(user, request.Password))
        {
            return TypedResults.Unauthorized();
        }

        IList<string> roles = await users.GetRolesAsync(user);
        DateTimeOffset expiresAt = DateTimeOffset.UtcNow.AddHours(1);
        return TypedResults.Ok(new LoginResponse(tokens.Create(user.UserName!, roles, expiresAt), expiresAt));
    }
}
