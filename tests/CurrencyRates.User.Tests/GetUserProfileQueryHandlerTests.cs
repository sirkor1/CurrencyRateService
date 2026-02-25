using CurrencyRates.User.Application.Users.Queries.GetUserProfile;
using CurrencyRates.User.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.User.Tests;

public class GetUserProfileQueryHandlerTests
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
        var handler = new GetUserProfileQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetUserProfileQuery(999), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User not found", result.Error);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ReturnsUserDto()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.Add(new CurrencyRates.Shared.Domain.Entities.User { Id = 1, Name = "alice", Password = "hashed" });
        await context.SaveChangesAsync();

        var handler = new GetUserProfileQueryHandler(context);

        // Act
        var result = await handler.Handle(new GetUserProfileQuery(1), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Data!.Id);
        Assert.Equal("alice", result.Data.Name);
    }
}