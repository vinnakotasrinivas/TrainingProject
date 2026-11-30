using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Orders.Api;

public interface ITokenIssuer
{
    string Create(string username, IEnumerable<string> roles, DateTimeOffset expiresAt);
}

public sealed class JwtTokenIssuer(IOptions<AuthOptions> options) : ITokenIssuer
{
    private readonly AuthOptions _options = options.Value;

    public string Create(string username, IEnumerable<string> roles, DateTimeOffset expiresAt)
    {
        Claim[] claims =
        [
            new Claim(ClaimTypes.Name, username),
            .. roles.Select(role => new Claim(ClaimTypes.Role, role)),
        ];
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt.UtcDateTime,
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
