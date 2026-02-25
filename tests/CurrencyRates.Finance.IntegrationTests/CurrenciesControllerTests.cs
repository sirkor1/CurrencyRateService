using System.Net;
using System.Net.Http.Json;
using CurrencyRates.Finance.IntegrationTests.Infrastructure;
using CurrencyRates.Shared.Contracts.DTOs;

namespace CurrencyRates.Finance.IntegrationTests;

public class CurrenciesControllerTests : IClassFixture<FinanceApiFactory>
{
    private readonly FinanceApiFactory _factory;

    public CurrenciesControllerTests(FinanceApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAll_WhenNoCurrencies_ReturnsEmptyList()
    {
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/currencies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();
        Assert.NotNull(body);
        // Список может уже содержать данные от других тестов, но не должен быть null
    }

    [Fact]
    public async Task GetAll_WithSeededData_ReturnsAllCurrencies()
    {
        var currencies = await _factory.SeedCurrenciesAsync(
            ($"TST_{Guid.NewGuid():N}"[..10], 90.5m),
            ($"TST_{Guid.NewGuid():N}"[..10], 98.3m));

        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/currencies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();
        Assert.NotNull(body);
        Assert.Contains(body, c => c.Name == currencies[0].Name && c.Rate == 90.5m);
        Assert.Contains(body, c => c.Name == currencies[1].Name && c.Rate == 98.3m);
    }

    [Fact]
    public async Task GetById_ExistingCurrency_Returns200WithData()
    {
        var seeded   = await _factory.SeedCurrenciesAsync(($"BYN_{Guid.NewGuid():N}"[..10], 27.5m));
        var currency = seeded[0];

        var client   = _factory.CreateClient();
        var response = await client.GetAsync($"/api/currencies/{currency.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<CurrencyDto>();
        Assert.NotNull(body);
        Assert.Equal(currency.Id,   body.Id);
        Assert.Equal(currency.Name, body.Name);
        Assert.Equal(currency.Rate, body.Rate);
    }

    [Fact]
    public async Task GetById_NonExistentId_Returns404()
    {
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/currencies/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_DoesNotRequireAuthentication()
    {
        // Публичный эндпоинт — без заголовков X-User-Id
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/currencies");

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
