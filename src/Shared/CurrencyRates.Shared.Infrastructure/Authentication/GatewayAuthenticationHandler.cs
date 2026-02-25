using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CurrencyRates.Shared.Infrastructure.Authentication;

/// <summary>
/// Аутентификация на основе заголовков, проставленных API Gateway.
/// Сервисы не валидируют JWT напрямую — доверяют только Gateway.
/// </summary>
public class GatewayAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Gateway";

    public const string UserIdHeader   = "X-User-Id";
    public const string UserNameHeader = "X-User-Name";
    public const string TokenJtiHeader = "X-Token-Jti";
    public const string TokenExpHeader = "X-Token-Exp";

    public GatewayAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserIdHeader, out var userIdValues) ||
            !int.TryParse(userIdValues.FirstOrDefault(), out var userId))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
        };

        var userName = Request.Headers[UserNameHeader].FirstOrDefault();
        if (!string.IsNullOrEmpty(userName))
            claims.Add(new Claim(ClaimTypes.Name, userName));

        // JTI и Exp нужны для logout в User-сервисе
        var jti = Request.Headers[TokenJtiHeader].FirstOrDefault();
        if (!string.IsNullOrEmpty(jti))
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, jti));

        var exp = Request.Headers[TokenExpHeader].FirstOrDefault();
        if (!string.IsNullOrEmpty(exp))
            claims.Add(new Claim(JwtRegisteredClaimNames.Exp, exp));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var ticket   = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
