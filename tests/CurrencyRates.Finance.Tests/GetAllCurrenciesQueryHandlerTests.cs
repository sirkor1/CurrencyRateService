using CurrencyRates.Finance.Application.Currencies.Queries.GetAllCurrencies;
using CurrencyRates.Shared.Domain.Entities;
using CurrencyRates.Finance.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests;

public class GetAllCurrenciesQueryHandlerTests
{
    private static TestFinanceDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestFinanceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task Handle_WhenNoCurrencies_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext();
        var handler = new GetAllCurrenciesQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetAllCurrenciesQuery(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!);
    }

    [Fact]
    public async Task Handle_ReturnsAllCurrencies()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.AddRange(
            new Currency { Id = 1, Name = "USD", Rate = 1.0m },
            new Currency { Id = 2, Name = "EUR", Rate = 0.9m }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllCurrenciesQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetAllCurrenciesQuery(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data!.Count);
        Assert.Contains(result.Data, c => c.Name == "USD" && c.Rate == 1.0m);
        Assert.Contains(result.Data, c => c.Name == "EUR" && c.Rate == 0.9m);
    }
}