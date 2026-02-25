namespace CurrencyRates.Shared.Contracts.DTOs;

public class RegisterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
