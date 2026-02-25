using CurrencyRates.Finance.Application.Favorites.Commands.RemoveFavorite;
using CurrencyRates.Shared.Domain.Entities;
using CurrencyRates.Finance.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests;

public class RemoveFavoriteCommandHandlerTests
{
    private static TestFinanceDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestFinanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenFavoriteNotFound_ReturnsFailure()
    {
        // Arrange
        await using var context = CreateContext();
        var handler = new RemoveFavoriteCommandHandler(context);

        // Act
        var result = await handler.Handle(new RemoveFavoriteCommand(1, 999), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Favorite not found", result.Error);
    }

    [Fact]
    public async Task Handle_WhenValid_RemovesFavoriteAndReturnsSuccess()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.Add(new Currency { Id = 1, Name = "USD", Rate = 1.0m });
        context.UserFavorites.Add(new UserFavorite { Id = 1, UserId = 1, CurrencyId = 1 });
        await context.SaveChangesAsync();

        var handler = new RemoveFavoriteCommandHandler(context);

        // Act
        var result = await handler.Handle(new RemoveFavoriteCommand(1, 1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(context.UserFavorites);
    }
}