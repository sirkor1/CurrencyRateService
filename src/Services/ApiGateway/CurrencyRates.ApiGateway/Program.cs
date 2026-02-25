using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.Shared.Infrastructure.Extensions;
using CurrencyRates.Shared.Infrastructure.TokenBlacklist;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("reverseproxy.user-api.json", optional: false, reloadOnChange: true)
    .AddJsonFile("reverseproxy.finance-api.json", optional: false, reloadOnChange: true);

builder.Services.AddTokenBlacklist(builder.Configuration);

// Регистрируем JWT-опции через options-паттерн, чтобы они читались лениво
// (после применения всех источников конфигурации, включая тестовые переопределения).
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// Конфигурируем JwtBearerOptions лениво: значения из IOptions<JwtOptions> разрешаются
// из DI-контейнера при первом обращении, уже после завершения сборки хоста.
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearerOpts, jwtOpts) =>
    {
        var opts = jwtOpts.Value;
        bearerOpts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = opts.Issuer,
            ValidAudience            = opts.Audience,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.Secret)),
            ClockSkew                = TimeSpan.Zero
        };
        bearerOpts.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                if (string.IsNullOrEmpty(jti))
                {
                    context.Fail("Token is missing jti claim");
                    return;
                }

                var blacklist = context.HttpContext.RequestServices
                    .GetRequiredService<ITokenBlacklist>();
                if (await blacklist.IsRevokedAsync(jti))
                    context.Fail("Token has been revoked");
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(ctx =>
    {
        ctx.AddRequestTransform(transform =>
        {
            transform.ProxyRequest.Headers.Remove(GatewayAuthenticationHandler.UserIdHeader);
            transform.ProxyRequest.Headers.Remove(GatewayAuthenticationHandler.UserNameHeader);
            transform.ProxyRequest.Headers.Remove(GatewayAuthenticationHandler.TokenJtiHeader);
            transform.ProxyRequest.Headers.Remove(GatewayAuthenticationHandler.TokenExpHeader);

            var user = transform.HttpContext.User;
            if (user.Identity?.IsAuthenticated == true)
            {
                var userId   = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = user.FindFirst(ClaimTypes.Name)?.Value;
                var jti      = user.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                var exp      = user.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

                if (userId != null)
                    transform.ProxyRequest.Headers
                        .TryAddWithoutValidation(GatewayAuthenticationHandler.UserIdHeader, userId);
                if (userName != null)
                    transform.ProxyRequest.Headers
                        .TryAddWithoutValidation(GatewayAuthenticationHandler.UserNameHeader, userName);
                if (jti != null)
                    transform.ProxyRequest.Headers
                        .TryAddWithoutValidation(GatewayAuthenticationHandler.TokenJtiHeader, jti);
                if (exp != null)
                    transform.ProxyRequest.Headers
                        .TryAddWithoutValidation(GatewayAuthenticationHandler.TokenExpHeader, exp);
            }

            return ValueTask.CompletedTask;
        });
    });

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();

app.Run();

public partial class Program { }
