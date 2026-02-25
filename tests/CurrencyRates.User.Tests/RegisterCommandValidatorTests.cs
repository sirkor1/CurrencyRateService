using CurrencyRates.User.Application.Users.Commands.Register;

namespace CurrencyRates.User.Tests;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenNameIsEmpty_ReturnsValidationError()
    {
        var result = _validator.Validate(new RegisterCommand("", "password123"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name" && e.ErrorMessage == "Name is required");
    }

    [Fact]
    public void Validate_WhenNameIsTooShort_ReturnsValidationError()
    {
        var result = _validator.Validate(new RegisterCommand("ab", "password123"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name" && e.ErrorMessage == "Name must be at least 3 characters");
    }

    [Fact]
    public void Validate_WhenPasswordIsEmpty_ReturnsValidationError()
    {
        var result = _validator.Validate(new RegisterCommand("alice", ""));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Password" && e.ErrorMessage == "Password is required");
    }

    [Fact]
    public void Validate_WhenPasswordIsTooShort_ReturnsValidationError()
    {
        var result = _validator.Validate(new RegisterCommand("alice", "123"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Password" && e.ErrorMessage == "Password must be at least 6 characters");
    }

    [Fact]
    public void Validate_WhenValid_ReturnsNoErrors()
    {
        var result = _validator.Validate(new RegisterCommand("alice", "password123"));

        Assert.True(result.IsValid);
    }
}
