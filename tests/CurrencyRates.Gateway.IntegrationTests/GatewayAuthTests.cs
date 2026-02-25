using System.Net;
using CurrencyRates.Gateway.IntegrationTests.Infrastructure;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace CurrencyRates.Gateway.IntegrationTests;

/// <summary>
/// Тестирует логику API Gateway:
/// - JWT-валидация (подпись, срок, блэклист)
/// - Проброс заголовков X-User-Id / X-Token-Jti к downstream
/// - Защита от header injection клиентом
/// </summary>
public class GatewayAuthTests : IClassFixture<GatewayApiFactory>
{
    private readonly GatewayApiFactory _factory;

    public GatewayAuthTests(GatewayApiFactory factory) => _factory = factory;

    private void SetupDownstreamOk()
    {
        foreach (var mock in new[] { _factory.UserApiMock, _factory.FinanceApiMock })
        {
            mock.Reset();
            mock.Given(Request.Create())
                .RespondWith(Response.Create().WithStatusCode(200).WithBody("[]"));
        }
    }

    private static string? GetHeader(WireMock.Logging.ILogEntry entry, string headerName)
    {
        if (entry.RequestMessage.Headers is null) return null;
        return entry.RequestMessage.Headers.TryGetValue(headerName, out var values)
            ? values.FirstOrDefault()
            : null;
    }
    
    [Fact]
    public async Task Request_WithValidJwt_IsForwardedToDownstream()
    {
        SetupDownstreamOk();
        var token  = JwtTestHelper.GenerateToken(userId: 1);
        var client = _factory.CreateClientWithToken(token);

        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Request_WithExpiredJwt_Returns401()
    {
        var token  = JwtTestHelper.GenerateToken(userId: 1, expiresIn: TimeSpan.FromSeconds(-1));
        var client = _factory.CreateClientWithToken(token);

        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Request_WithInvalidSignature_Returns401()
    {
        var tokenWithWrongKey = JwtTestHelper.GenerateToken(userId: 1);

        var tampered = tokenWithWrongKey[..^3] + "XXX";
        var client   = _factory.CreateClientWithToken(tampered);

        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Request_WithoutToken_OnProtectedRoute_Returns401()
    {
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Request_WithoutToken_OnPublicRoute_IsForwarded()
    {
        SetupDownstreamOk();
        var client   = _factory.CreateClient();
        var response = await client.GetAsync("/api/currencies");

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }


    [Fact]
    public async Task Request_WithRevokedToken_Returns401()
    {
        var jti   = Guid.NewGuid().ToString();
        var token = JwtTestHelper.GenerateToken(userId: 1, jtiOverride: jti);

        await _factory.RevokeTokenAsync(jti, TimeSpan.FromHours(1));

        var client   = _factory.CreateClientWithToken(token);
        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Request_AfterTokenExpiry_BlacklistEntryIsIgnored()
    {
        var expiredToken = JwtTestHelper.GenerateToken(
            userId: 2, expiresIn: TimeSpan.FromSeconds(-5));

        var client   = _factory.CreateClientWithToken(expiredToken);
        var response = await client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }


    [Fact]
    public async Task Request_WithValidJwt_ForwardsUserIdToDownstream()
    {
        SetupDownstreamOk();
        var token  = JwtTestHelper.GenerateToken(userId: 42, userName: "alice");
        var client = _factory.CreateClientWithToken(token);

        await client.GetAsync("/api/favorites");

        var entry = _factory.FinanceApiMock.LogEntries.LastOrDefault();
        Assert.NotNull(entry);
        var receivedId = GetHeader(entry, "X-User-Id");

        Assert.Equal("42", receivedId);
    }

    [Fact]
    public async Task Request_WithValidJwt_ForwardsJtiToDownstream()
    {
        SetupDownstreamOk();
        var jti    = Guid.NewGuid().ToString();
        var token  = JwtTestHelper.GenerateToken(userId: 7, jtiOverride: jti);
        var client = _factory.CreateClientWithToken(token);

        await client.GetAsync("/api/favorites");

        var entry       = _factory.FinanceApiMock.LogEntries.LastOrDefault();
        Assert.NotNull(entry);
        var receivedJti = GetHeader(entry, "X-Token-Jti");

        Assert.Equal(jti, receivedJti);
    }
    
    [Fact]
    public async Task Request_ClientSendsForgedXUserId_DownstreamGetsRealId()
    {
        SetupDownstreamOk();
        
        var token  = JwtTestHelper.GenerateToken(userId: 5);
        var client = _factory.CreateClientWithToken(token);

        client.DefaultRequestHeaders.Add("X-User-Id", "999");

        await client.GetAsync("/api/favorites");

        var entry = _factory.FinanceApiMock.LogEntries.LastOrDefault();
        Assert.NotNull(entry);
        var receivedId = GetHeader(entry, "X-User-Id");

        Assert.Equal("5", receivedId);
    }

    [Fact]
    public async Task Request_ClientSendsForgedXUserId_WithoutToken_HeaderIsStripped()
    {
        SetupDownstreamOk();
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-User-Id", "999");

        await client.GetAsync("/api/currencies");

        var entry      = _factory.FinanceApiMock.LogEntries.LastOrDefault();
        Assert.NotNull(entry);
        var receivedId = GetHeader(entry, "X-User-Id");

        Assert.Null(receivedId);
    }
}
