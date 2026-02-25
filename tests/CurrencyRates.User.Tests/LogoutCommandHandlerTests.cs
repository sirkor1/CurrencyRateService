using CurrencyRates.Shared.Infrastructure.TokenBlacklist;
using CurrencyRates.User.Application.Users.Commands.Logout;
using NSubstitute;

namespace CurrencyRates.User.Tests;

public class LogoutCommandHandlerTests
{
    [Fact]
    public async Task Handle_RevokesTokenWithCorrectParameters()
    {
        // Arrange
        var tokenBlacklist = Substitute.For<ITokenBlacklist>();
        var handler = new LogoutCommandHandler(tokenBlacklist);
        var jti = "test-jti-123";
        var expiresAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        await handler.Handle(new LogoutCommand(jti, expiresAt), CancellationToken.None);

        // Assert
        await tokenBlacklist.Received(1).RevokeAsync(jti, expiresAt);
    }

    [Fact]
    public async Task Handle_ReturnsSuccess()
    {
        // Arrange
        var tokenBlacklist = Substitute.For<ITokenBlacklist>();
        var handler = new LogoutCommandHandler(tokenBlacklist);

        // Act
        var result = await handler.Handle(
            new LogoutCommand("any-jti", DateTime.UtcNow.AddHours(1)),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
    }
}
