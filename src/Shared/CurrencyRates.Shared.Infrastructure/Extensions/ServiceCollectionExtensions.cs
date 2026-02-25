using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.Shared.Infrastructure.TokenBlacklist;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CurrencyRates.Shared.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует JWT-генератор, хэшер паролей и Redis-блэклист.
    /// Используется User-сервисом: ему нужно генерировать токены и отзывать их.
    /// </summary>
    public static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddTokenBlacklist(configuration);

        return services;
    }

    /// <summary>
    /// Регистрирует только Redis-блэклист.
    /// Используется API Gateway: ему нужно проверять отозванные токены.
    /// </summary>
    public static IServiceCollection AddTokenBlacklist(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var cfg  = sp.GetRequiredService<IConfiguration>();
            var opts = cfg.GetSection(RedisOptions.SectionName).Get<RedisOptions>() ?? new RedisOptions();
            return ConnectionMultiplexer.Connect(opts.ConnectionString);
        });
        services.AddSingleton<ITokenBlacklist, RedisTokenBlacklist>();

        return services;
    }

    /// <summary>
    /// Регистрирует схему аутентификации на основе заголовков от Gateway.
    /// Используется сервисами вместо прямой JWT-валидации.
    /// </summary>
    public static IServiceCollection AddGatewayAuthentication(
        this IServiceCollection services)
    {
        services.AddAuthentication(GatewayAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, GatewayAuthenticationHandler>(
                GatewayAuthenticationHandler.SchemeName, null);
        services.AddAuthorization();

        return services;
    }
}
