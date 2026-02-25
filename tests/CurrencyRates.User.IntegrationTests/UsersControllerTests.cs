using System.Net;
using System.Net.Http.Json;
using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.IntegrationTests.Infrastructure;

namespace CurrencyRates.User.IntegrationTests;

public class UsersControllerTests : IClassFixture<UserApiFactory>
{
    private readonly UserApiFactory _factory;

    public UsersControllerTests(UserApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetProfile_WithValidUserId_ReturnsUserProfile()
    {
        // Сначала регистрируем пользователя, получаем его реальный ID
        var name   = $"prof_{Guid.NewGuid():N}"[..20];
        var anon   = _factory.CreateClient();

        var reg  = await anon.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "pass123" });
        var user = await reg.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(user);

        // Имитируем заголовки от Gateway с корректным userId
        var auth = _factory.CreateAuthenticatedClient(user.Id, user.Name);

        var response = await auth.GetAsync("/api/users/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var profile = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(profile);
        Assert.Equal(user.Id,   profile.Id);
        Assert.Equal(user.Name, profile.Name);
    }

    [Fact]
    public async Task GetProfile_WithoutAuthHeaders_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/users/profile");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetProfile_NonExistentUserId_Returns404()
    {
        // Gateway передал заголовок с ID несуществующего пользователя
        var client = _factory.CreateAuthenticatedClient(userId: 999999);

        var response = await client.GetAsync("/api/users/profile");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
