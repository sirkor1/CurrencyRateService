using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CurrencyRates.Gateway.IntegrationTests.Infrastructure;

public static class JwtTestHelper
{
    public const string TestSecret   = "TestSecretKeyForIntegrationTestsAtLeast32Chars!";
    public const string TestIssuer   = "TestIssuer";
    public const string TestAudience = "TestAudience";

    /// <summary>Генерирует валидный JWT с нужным userId и сроком действия.</summary>
    public static string GenerateToken(
        int      userId,
        string   userName   = "testuser",
        TimeSpan? expiresIn = null,
        string?  jtiOverride = null)
    {
        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jti    = jtiOverride ?? Guid.NewGuid().ToString();
        var expiry = DateTime.UtcNow.Add(expiresIn ?? TimeSpan.FromHours(1));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  userId.ToString()),
            new Claim(ClaimTypes.Name,               userName),
            new Claim(JwtRegisteredClaimNames.Jti,  jti),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer:             TestIssuer,
            audience:           TestAudience,
            claims:             claims,
            expires:            expiry,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>Возвращает JTI (jti claim) из уже выпущенного токена.</summary>
    public static string ExtractJti(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt     = handler.ReadJwtToken(token);
        return jwt.Id;
    }

    /// <summary>Возвращает exp (Unix timestamp) из токена.</summary>
    public static long ExtractExp(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt     = handler.ReadJwtToken(token);
        return ((DateTimeOffset)jwt.ValidTo).ToUnixTimeSeconds();
    }
}
