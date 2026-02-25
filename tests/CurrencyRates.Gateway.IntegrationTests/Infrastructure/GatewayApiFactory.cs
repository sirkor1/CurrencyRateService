using CurrencyRates.Shared.Infrastructure.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.Redis;
using WireMock.Server;

namespace CurrencyRates.Gateway.IntegrationTests.Infrastructure;

public class GatewayApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly RedisContainer _redis = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .Build();

    // WireMock-серверы имитируют downstream-сервисы
    public WireMockServer UserApiMock    { get; private set; } = null!;
    public WireMockServer FinanceApiMock { get; private set; } = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                // Перенаправляем кластеры на WireMock
                ["ReverseProxy:Clusters:user-cluster:Destinations:destination1:Address"]    = UserApiMock.Url,
                ["ReverseProxy:Clusters:finance-cluster:Destinations:destination1:Address"] = FinanceApiMock.Url,

                // Redis для проверки блэклиста
                ["Redis:ConnectionString"] = _redis.GetConnectionString(),

                // JWT-конфиг должен совпадать с JwtTestHelper
                ["Jwt:Secret"]   = JwtTestHelper.TestSecret,
                ["Jwt:Issuer"]   = JwtTestHelper.TestIssuer,
                ["Jwt:Audience"] = JwtTestHelper.TestAudience
            });
        });
    }

    /// <summary>Создаёт HttpClient с Bearer-токеном для указанного пользователя.</summary>
    public HttpClient CreateClientWithToken(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>Записывает JTI в Redis-блэклист (имитирует logout).</summary>
    public async Task RevokeTokenAsync(string jti, TimeSpan ttl)
    {
        var redis = StackExchange.Redis.ConnectionMultiplexer
            .Connect(_redis.GetConnectionString());
        await redis.GetDatabase().StringSetAsync($"revoked:{jti}", 1, ttl);
        redis.Dispose();
    }

    public async Task InitializeAsync()
    {
        // WireMock стартует ДО ConfigureWebHost, чтобы адреса были готовы
        UserApiMock    = WireMockServer.Start();
        FinanceApiMock = WireMockServer.Start();
        await _redis.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        UserApiMock.Stop();
        FinanceApiMock.Stop();
        await _redis.DisposeAsync();
    }
}
