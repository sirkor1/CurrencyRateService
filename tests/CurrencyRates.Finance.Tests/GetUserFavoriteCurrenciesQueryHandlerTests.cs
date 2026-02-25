using CurrencyRates.Finance.Application.Currencies.Queries.GetUserFavoriteCurrencies;
using CurrencyRates.Shared.Domain.Entities;
using CurrencyRates.Finance.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests;

public class GetUserFavoriteCurrenciesQueryHandlerTests
{
    private static TestFinanceDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestFinanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenNoFavorites_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext();
        var handler = new GetUserFavoriteCurrenciesQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetUserFavoriteCurrenciesQuery(1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!);
    }

    [Fact]
    public async Task Handle_ReturnsUserFavoriteCurrencies()
    {
        // Arrange
        await using var context = CreateContext();
        var currency = new Currency { Id = 1, Name = "USD", Rate = 1.0m };
        context.Currencies.Add(currency);
        context.UserFavorites.Add(new UserFavorite { Id = 1, UserId = 1, CurrencyId = 1 });
        await context.SaveChangesAsync();

        var handler = new GetUserFavoriteCurrenciesQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetUserFavoriteCurrenciesQuery(1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!);
        Assert.Equal("USD", result.Data![0].Name);
        Assert.Equal(1.0m, result.Data[0].Rate);
    }

    [Fact]
    public async Task Handle_ReturnsOnlyCurrentUserFavorites()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.AddRange(
            new Currency { Id = 1, Name = "USD", Rate = 1.0m },
            new Currency { Id = 2, Name = "EUR", Rate = 0.9m }
        );
        context.UserFavorites.AddRange(
            new UserFavorite { Id = 1, UserId = 1, CurrencyId = 1 },
            new UserFavorite { Id = 2, UserId = 2, CurrencyId = 2 }
        );
        await context.SaveChangesAsync();

        var handler = new GetUserFavoriteCurrenciesQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetUserFavoriteCurrenciesQuery(1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!);
        Assert.Equal("USD", result.Data![0].Name);
    }
}