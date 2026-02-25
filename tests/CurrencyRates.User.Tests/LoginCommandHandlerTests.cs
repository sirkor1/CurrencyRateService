using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.User.Application.Users.Commands.Login;
using CurrencyRates.User.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace CurrencyRates.User.Tests;

public class LoginCommandHandlerTests
{
    private static TestApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        var handler = new LoginCommandHandler(
            context,
            Substitute.For<IPasswordHasher>(),
            Substitute.For<IJwtTokenGenerator>());

        // Act
        var result = await handler.Handle(new LoginCommand("unknown", "pass"), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid credentials", result.Error);
    }

    [Fact]
    public async Task Handle_WhenPasswordInvalid_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.Add(new CurrencyRates.Shared.Domain.Entities.User { Name = "alice", Password = "hashed" });
        await context.SaveChangesAsync();

        var passwordHasher = Substitute.For<IPasswordHasher>();
        passwordHasher.VerifyPassword("wrongpass", "hashed").Returns(false);

        var handler = new LoginCommandHandler(context, passwordHasher, Substitute.For<IJwtTokenGenerator>());

        // Act
        var result = await handler.Handle(new LoginCommand("alice", "wrongpass"), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid credentials", result.Error);
    }

    [Fact]
    public async Task Handle_WhenValidCredentials_ReturnsTokenSuccess()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.Add(new CurrencyRates.Shared.Domain.Entities.User { Id = 1, Name = "alice", Password = "hashed" });
        await context.SaveChangesAsync();

        var passwordHasher = Substitute.For<IPasswordHasher>();
        passwordHasher.VerifyPassword("password", "hashed").Returns(true);

        var jwtGenerator = Substitute.For<IJwtTokenGenerator>();
        jwtGenerator.GenerateToken(1, "alice").Returns("jwt_token");
        jwtGenerator.GetExpiryMinutes().Returns(60);

        var handler = new LoginCommandHandler(context, passwordHasher, jwtGenerator);

        // Act
        var result = await handler.Handle(new LoginCommand("alice", "password"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("jwt_token", result.Data!.Token);
        Assert.Equal(3600, result.Data.ExpiresIn);
    }
}