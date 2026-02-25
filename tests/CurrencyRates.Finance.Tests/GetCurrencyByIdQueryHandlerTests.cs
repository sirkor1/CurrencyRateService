using CurrencyRates.Finance.Application.Currencies.Queries.GetCurrencyById;
using CurrencyRates.Shared.Domain.Entities;
using CurrencyRates.Finance.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests;

public class GetCurrencyByIdQueryHandlerTests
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
        var handler = new GetCurrencyByIdQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetCurrencyByIdQuery(999), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Currency not found", result.Error);
    }

    [Fact]
    public async Task Handle_WhenCurrencyExists_ReturnsCurrencyDto()
    {
        // Arrange
        await using var context = CreateContext();
        context.Currencies.Add(new Currency { Id = 1, Name = "USD", Rate = 1.0m });
        await context.SaveChangesAsync();

        var handler = new GetCurrencyByIdQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetCurrencyByIdQuery(1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.Id);
        Assert.Equal("USD", result.Data.Name);
        Assert.Equal(1.0m, result.Data.Rate);
    }
}