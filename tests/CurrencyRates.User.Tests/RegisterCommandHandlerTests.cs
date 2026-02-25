using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.User.Application.Users.Commands.Register;
using CurrencyRates.User.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace CurrencyRates.User.Tests;

public class RegisterCommandHandlerTests
{
    private static TestApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenUserNameAlreadyExists_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.Add(new CurrencyRates.Shared.Domain.Entities.User { Name = "alice", Password = "hashed" });
        await context.SaveChangesAsync();

        var passwordHasher = Substitute.For<IPasswordHasher>();
        var handler = new RegisterCommandHandler(context, passwordHasher);

        // Act
        var result = await handler.Handle(new RegisterCommand("alice", "password"), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User with this name already exists", result.Error);
    }

    [Fact]
    public async Task Handle_WhenNewUser_CreatesUserAndReturnsSuccess()
    {
        // Arrange
        await using var context = CreateContext();
        var passwordHasher = Substitute.For<IPasswordHasher>();
        passwordHasher.HashPassword("password").Returns("hashed_password");

        var handler = new RegisterCommandHandler(context, passwordHasher);

        // Act
        var result = await handler.Handle(new RegisterCommand("bob", "password"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("bob", result.Data.Name);
        Assert.Single(context.Users);
    }
}