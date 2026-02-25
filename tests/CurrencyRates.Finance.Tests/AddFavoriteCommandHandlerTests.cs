using CurrencyRates.Finance.Application.Favorites.Commands.AddFavorite;
using CurrencyRates.Shared.Domain.Entities;
using CurrencyRates.Finance.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests;

public class AddFavoriteCommandHandlerTests
{
    private static TestFinanceDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestFinanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenCurrencyNotFound_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        var handler = new AddFavoriteCommandHandler(context);

        // Act
        var result = await handler.Handle(new AddFavoriteCommand(1, 999), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Currency not found", result.Error);
    }

    [Fact]
    public async Task Handle_WhenAlreadyFavorite_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.Add(new Currency { Id = 1, Name = "USD", Rate = 1.0m });
        context.UserFavorites.Add(new UserFavorite { Id = 1, UserId = 1, CurrencyId = 1 });
        await context.SaveChangesAsync();

        var handler = new AddFavoriteCommandHandler(context);

        // Act
        var result = await handler.Handle(new AddFavoriteCommand(1, 1), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Currency is already in favorites", result.Error);
    }

    [Fact]
    public async Task Handle_WhenValid_AddsFavoriteAndReturnsSuccess()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.Add(new Currency { Id = 1, Name = "USD", Rate = 1.0m });
        await context.SaveChangesAsync();

        var handler = new AddFavoriteCommandHandler(context);

        // Act
        var result = await handler.Handle(new AddFavoriteCommand(1, 1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(context.UserFavorites);
    }
}