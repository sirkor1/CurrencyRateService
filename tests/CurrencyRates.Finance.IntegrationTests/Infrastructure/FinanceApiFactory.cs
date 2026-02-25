using CurrencyRates.Finance.Infrastructure.Persistence;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace CurrencyRates.Finance.IntegrationTests.Infrastructure;

public class FinanceApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = _postgres.GetConnectionString()
            });
        });
    }

    /// <summary>Создаёт HttpClient с заголовком X-User-Id (имитация Gateway).</summary>
    public HttpClient CreateAuthenticatedClient(int userId)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-User-Id", userId.ToString());
        return client;
    }

    /// <summary>Вставляет тестовые валюты напрямую через DbContext.</summary>
    public async Task<List<Currency>> SeedCurrenciesAsync(params (string Name, decimal Rate)[] currencies)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();

        var entities = currencies.Select(c => new Currency { Name = c.Name, Rate = c.Rate }).ToList();
        db.Currencies.AddRange(entities);
        await db.SaveChangesAsync();
        return entities;
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public new async Task DisposeAsync() => await _postgres.DisposeAsync();
}
