using CurrencyRates.Finance.Application.Favorites.Commands.AddFavorite;

namespace CurrencyRates.Finance.Tests;

public class AddFavoriteCommandValidatorTests
{
    private readonly AddFavoriteCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenUserIdIsZero_ReturnsValidationError()
    {
        var result = _validator.Validate(new AddFavoriteCommand(0, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "UserId" && e.ErrorMessage == "UserId must be greater than 0");
    }

    [Fact]
    public void Validate_WhenUserIdIsNegative_ReturnsValidationError()
    {
        var result = _validator.Validate(new AddFavoriteCommand(-1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "UserId");
    }

    [Fact]
    public void Validate_WhenCurrencyIdIsZero_ReturnsValidationError()
    {
        var result = _validator.Validate(new AddFavoriteCommand(1, 0));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "CurrencyId" && e.ErrorMessage == "CurrencyId must be greater than 0");
    }

    [Fact]
    public void Validate_WhenCurrencyIdIsNegative_ReturnsValidationError()
    {
        var result = _validator.Validate(new AddFavoriteCommand(1, -5));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "CurrencyId");
    }

    [Fact]
    public void Validate_WhenValid_ReturnsNoErrors()
    {
        var result = _validator.Validate(new AddFavoriteCommand(1, 1));

        Assert.True(result.IsValid);
    }
}
