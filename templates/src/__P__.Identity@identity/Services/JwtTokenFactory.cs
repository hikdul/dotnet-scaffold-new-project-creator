using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using __P__.Application.Contracts.Identity;
// #if MULTITENANT
using __P__.Identity.Security;
// #endif
using __P__.Identity.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace __P__.Identity.Services;

/// <summary>Creates signed JWTs from the "Jwt" configuration section (Key, Issuer, Audience, ExpireMinutes).</summary>
public class JwtTokenFactory
{
    public const int MinimumKeyLength = 32;
    private readonly IConfiguration configuration;

    public JwtTokenFactory(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public AuthToken Create(User user)
    {
        var key = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < MinimumKeyLength)
            throw new InvalidOperationException(
                $"Jwt:Key is missing or shorter than {MinimumKeyLength} bytes. Set it with: dotnet user-secrets set \"Jwt:Key\" \"<secret>\" --project src/__P__.API"
            );

        var expiresAt = DateTime.UtcNow.AddMinutes(configuration.GetValue("Jwt:ExpireMinutes", 60));
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        if (!string.IsNullOrEmpty(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
// #if MULTITENANT
        claims.Add(new Claim(AppClaimTypes.TenantId, user.TenantId.ToString()));
// #endif

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256
            )
        );

        return new AuthToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
