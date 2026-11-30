using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Orders.Api;

public static class IdentitySeed
{
    public static async Task EnsureUsersAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        SeedUser[] seeds = services.GetRequiredService<IOptions<AuthOptions>>().Value.SeedUsers;

        foreach (string role in seeds.SelectMany(user => user.Roles).Distinct(StringComparer.Ordinal))
        {
            if (await roles.RoleExistsAsync(role))
            {
                continue;
            }

            IdentityResult created = await roles.CreateAsync(new IdentityRole(role));
            if (!created.Succeeded)
            {
                throw new InvalidOperationException($"Could not create role '{role}': {Describe(created)}");
            }
        }

        foreach (SeedUser seed in seeds)
        {
            if (await users.FindByNameAsync(seed.Username) is not null)
            {
                continue;
            }

            var user = new AppUser { UserName = seed.Username };
            IdentityResult created = await users.CreateAsync(user, seed.Password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException($"Could not create user '{seed.Username}': {Describe(created)}");
            }

            if (seed.Roles.Length == 0)
            {
                continue;
            }

            IdentityResult assigned = await users.AddToRolesAsync(user, seed.Roles);
            if (!assigned.Succeeded)
            {
                throw new InvalidOperationException($"Could not assign roles to '{seed.Username}': {Describe(assigned)}");
            }
        }
    }

    private static string Describe(IdentityResult result) =>
        string.Join(" ", result.Errors.Select(error => error.Description));
}
