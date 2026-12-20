using System.Security.Claims;
using System.Text;
using InvoiceDesk.Application.Auth;
using InvoiceDesk.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace InvoiceDesk.Infrastructure.Authentication;

public sealed class JwtTokenGenerator
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly SigningCredentials _signingCredentials;

    public JwtTokenGenerator(IOptions<JwtOptions> jwtOptions)
    {
        var options = jwtOptions.Value;

        _issuer = options.Issuer;
        _audience = options.Audience;

        _signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            SecurityAlgorithms.HmacSha256);
    }

    public LoginResult GenerateToken(ApplicationUser user, IEnumerable<string> roles)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(roles);

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException("The user's email address is missing.");
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email)
        };

        claims.AddRange(roles.Select(role => new Claim(CustomClaimTypes.Role, role)));

        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(15);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _issuer,
            Audience = _audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = _signingCredentials
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new LoginResult(token, expiresAt);
    }
}
