namespace CurrencyRates.Shared.Contracts.DTOs;

public class JwtTokenResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}
