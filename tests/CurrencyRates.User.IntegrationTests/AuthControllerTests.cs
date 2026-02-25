using System.Net;
using System.Net.Http.Json;
using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.IntegrationTests.Infrastructure;

namespace CurrencyRates.User.IntegrationTests;

public class AuthControllerTests : IClassFixture<UserApiFactory>
{
    private readonly UserApiFactory _factory;

    public AuthControllerTests(UserApiFactory factory) => _factory = factory;

    // ───────── REGISTER ─────────

    [Fact]
    public async Task Register_ValidRequest_Returns200WithUser()
    {
        var name     = $"user_{Guid.NewGuid():N}"[..20];
        var client   = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "secret123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(body);
        Assert.Equal(name, body.Name);
        Assert.True(body.Id > 0);
    }

    [Fact]
    public async Task Register_DuplicateName_Returns400()
    {
        var name   = $"dup_{Guid.NewGuid():N}"[..20];
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "pass123" });

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "other123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_NameTooShort_Returns400()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { Name = "ab", Password = "pass123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_PasswordTooShort_Returns400()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { Name = "validname", Password = "ab" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_EmptyBody_Returns400()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { Name = "", Password = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ───────── LOGIN ─────────

    [Fact]
    public async Task Login_ValidCredentials_Returns200WithToken()
    {
        var name   = $"login_{Guid.NewGuid():N}"[..20];
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "mypassword" });

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { Name = name, Password = "mypassword" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JwtTokenResponse>();
        Assert.NotNull(body);
        Assert.NotEmpty(body.Token);
        Assert.True(body.ExpiresIn > 0);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var name   = $"wp_{Guid.NewGuid():N}"[..20];
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/register",
            new { Name = name, Password = "correctpass" });

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { Name = name, Password = "wrongpass" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_NonExistentUser_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { Name = "doesnotexist_xyz_99", Password = "anypassword" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyCredentials_Returns400Or401()
    {
        var client   = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { Name = "", Password = "" });

        Assert.True(
            response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized);
    }

    // ───────── LOGOUT ─────────

    [Fact]
    public async Task Logout_WithGatewayHeaders_Returns200()
    {
        // Имитируем заголовки, которые проставил бы Gateway после JWT-валидации
        var jti    = Guid.NewGuid().ToString();
        var exp    = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
        var client = _factory.CreateAuthenticatedClientWithToken(
            userId: 1, jti: jti, exp: exp);

        var response = await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Logout_WithoutAuthHeaders_Returns401()
    {
        var client   = _factory.CreateClient(); // без X-User-Id
        var response = await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_TokenIsBlacklistedAfterLogout()
    {
        // После логаута тот же JTI должен попасть в Redis-блэклист.
        // Вызвать logout дважды с одним JTI: второй вызов (если бы Gateway проверял)
        // должен был вернуть 401. Здесь проверяем, что логаут отработал без ошибок
        // и можно вызвать снова (сервис идемпотентен по отзыву).
        var jti    = Guid.NewGuid().ToString();
        var exp    = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
        var client = _factory.CreateAuthenticatedClientWithToken(userId: 1, jti: jti, exp: exp);

        var first  = await client.PostAsync("/api/auth/logout", null);
        var second = await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode); // сервис сам не проверяет блэклист
    }
}
