using System.Net;
using System.Net.Http.Json;
using CurrencyRates.Finance.IntegrationTests.Infrastructure;
using CurrencyRates.Shared.Contracts.DTOs;

namespace CurrencyRates.Finance.IntegrationTests;

public class FavoritesControllerTests : IClassFixture<FinanceApiFactory>
{
    private readonly FinanceApiFactory _factory;

    // Каждый тест использует уникальный userId, чтобы не пересекаться
    private static int _userIdCounter = 1000;
    private static int NextUserId() => Interlocked.Increment(ref _userIdCounter);

    public FavoritesControllerTests(FinanceApiFactory factory) => _factory = factory;

    // ───────── AUTH ─────────

    [Fact]
    public async Task GetFavorites_WithoutAuth_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AddFavorite_WithoutAuth_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsync("/api/favorites/1", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RemoveFavorite_WithoutAuth_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.DeleteAsync("/api/favorites/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ───────── ADD FAVORITE ─────────

    [Fact]
    public async Task AddFavorite_ValidCurrency_Returns200()
    {
        var currencies = await _factory.SeedCurrenciesAsync(($"ADD_{Guid.NewGuid():N}"[..10], 55m));
        var client     = _factory.CreateAuthenticatedClient(NextUserId());

        var response = await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AddFavorite_NonExistentCurrency_Returns400()
    {
        var client   = _factory.CreateAuthenticatedClient(NextUserId());
        var response = await client.PostAsync("/api/favorites/999999", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddFavorite_DuplicateCurrency_Returns400()
    {
        var currencies = await _factory.SeedCurrenciesAsync(($"DUP_{Guid.NewGuid():N}"[..10], 70m));
        var userId     = NextUserId();
        var client     = _factory.CreateAuthenticatedClient(userId);

        await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);
        var response = await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ───────── GET FAVORITES ─────────

    [Fact]
    public async Task GetFavorites_NoFavorites_ReturnsEmptyList()
    {
        var client   = _factory.CreateAuthenticatedClient(NextUserId());
        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();
        Assert.NotNull(body);
        Assert.Empty(body);
    }

    [Fact]
    public async Task GetFavorites_AfterAdding_ReturnsFavoritesCurrencies()
    {
        var currencies = await _factory.SeedCurrenciesAsync(
            ($"FA_{Guid.NewGuid():N}"[..10], 90m),
            ($"FB_{Guid.NewGuid():N}"[..10], 11m));

        var userId = NextUserId();
        var client = _factory.CreateAuthenticatedClient(userId);

        await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);
        await client.PostAsync($"/api/favorites/{currencies[1].Id}", null);

        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();
        Assert.NotNull(body);
        Assert.Equal(2, body.Count);
        Assert.Contains(body, c => c.Name == currencies[0].Name);
        Assert.Contains(body, c => c.Name == currencies[1].Name);
    }

    [Fact]
    public async Task GetFavorites_ReturnsOnlyCurrentUserFavorites()
    {
        var currencies = await _factory.SeedCurrenciesAsync(
            ($"U1_{Guid.NewGuid():N}"[..10], 80m),
            ($"U2_{Guid.NewGuid():N}"[..10], 20m));

        var user1 = _factory.CreateAuthenticatedClient(NextUserId());
        var user2 = _factory.CreateAuthenticatedClient(NextUserId());

        // Каждый пользователь добавляет свою валюту
        await user1.PostAsync($"/api/favorites/{currencies[0].Id}", null);
        await user2.PostAsync($"/api/favorites/{currencies[1].Id}", null);

        var response = await user1.GetAsync("/api/favorites");
        var body     = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();

        Assert.NotNull(body);
        Assert.Single(body);
        Assert.Equal(currencies[0].Name, body[0].Name);
        // Валюта второго пользователя не должна появиться
        Assert.DoesNotContain(body, c => c.Name == currencies[1].Name);
    }

    // ───────── REMOVE FAVORITE ─────────

    [Fact]
    public async Task RemoveFavorite_ExistingFavorite_Returns200()
    {
        var currencies = await _factory.SeedCurrenciesAsync(($"RM_{Guid.NewGuid():N}"[..10], 60m));
        var userId     = NextUserId();
        var client     = _factory.CreateAuthenticatedClient(userId);

        await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);
        var response = await client.DeleteAsync($"/api/favorites/{currencies[0].Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RemoveFavorite_AfterRemoval_DisappearsFromList()
    {
        var currencies = await _factory.SeedCurrenciesAsync(($"RD_{Guid.NewGuid():N}"[..10], 45m));
        var userId     = NextUserId();
        var client     = _factory.CreateAuthenticatedClient(userId);

        await client.PostAsync($"/api/favorites/{currencies[0].Id}", null);
        await client.DeleteAsync($"/api/favorites/{currencies[0].Id}");

        var response = await client.GetAsync("/api/favorites");
        var body     = await response.Content.ReadFromJsonAsync<List<CurrencyDto>>();

        Assert.NotNull(body);
        Assert.Empty(body);
    }

    [Fact]
    public async Task RemoveFavorite_NotInFavorites_Returns404()
    {
        var currencies = await _factory.SeedCurrenciesAsync(($"NF_{Guid.NewGuid():N}"[..10], 35m));
        var client     = _factory.CreateAuthenticatedClient(NextUserId());

        // Не добавляли — пробуем удалить
        var response = await client.DeleteAsync($"/api/favorites/{currencies[0].Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
