using CurrencyRates.User.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections;
using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CurrencyRates.User.IntegrationTests.Infrastructure;

public class UserApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    private readonly RedisContainer _redis = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _postgres.GetConnectionString(),
                ["Redis:ConnectionString"]              = _redis.GetConnectionString(),
                ["Jwt:Secret"]         = "TestSecretKeyForIntegrationTestsAtLeast32Chars!",
                ["Jwt:Issuer"]         = "TestIssuer",
                ["Jwt:Audience"]       = "TestAudience",
                ["Jwt:ExpiryMinutes"]  = "60"
            });
        });

        // Отключаем rate limiting в тестах: накопленные запросы из разных тест-методов
        // (register + login) могут исчерпать лимит (PermitLimit=10) до завершения класса.
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(IConfigureOptions<RateLimiterOptions>))
                .ToList();
            foreach (var d in descriptors)
                services.Remove(d);

            services.AddRateLimiter(options =>
            {
                options.AddPolicy<string>("auth",    _ => RateLimitPartition.GetNoLimiter("_"));
                options.AddPolicy<string>("general", _ => RateLimitPartition.GetNoLimiter("_"));
            });
        });
    }

    /// <summary>Создаёт HttpClient с заголовками аутентифицированного пользователя (имитация Gateway).</summary>
    public HttpClient CreateAuthenticatedClient(int userId, string userName = "testuser")
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-User-Id",   userId.ToString());
        client.DefaultRequestHeaders.Add("X-User-Name", userName);
        return client;
    }

    /// <summary>Создаёт HttpClient с полными заголовками — включая JTI и Exp (нужно для logout).</summary>
    public HttpClient CreateAuthenticatedClientWithToken(int userId, string jti, long exp, string userName = "testuser")
    {
        var client = CreateAuthenticatedClient(userId, userName);
        client.DefaultRequestHeaders.Add("X-Token-Jti", jti);
        client.DefaultRequestHeaders.Add("X-Token-Exp", exp.ToString());
        return client;
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await _redis.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await _redis.DisposeAsync();
    }
}
