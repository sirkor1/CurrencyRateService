using CurrencyRates.User.Application.Users.Commands.Login;

namespace CurrencyRates.User.Tests;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenNameIsEmpty_ReturnsValidationError()
    {
        var result = _validator.Validate(new LoginCommand("", "password"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name" && e.ErrorMessage == "Name is required");
    }

    [Fact]
    public void Validate_WhenPasswordIsEmpty_ReturnsValidationError()
    {
        var result = _validator.Validate(new LoginCommand("alice", ""));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Password" && e.ErrorMessage == "Password is required");
    }

    [Fact]
    public void Validate_WhenValid_ReturnsNoErrors()
    {
        var result = _validator.Validate(new LoginCommand("alice", "password"));

        Assert.True(result.IsValid);
    }
}
