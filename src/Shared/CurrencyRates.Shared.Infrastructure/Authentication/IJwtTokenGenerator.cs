namespace CurrencyRates.Shared.Infrastructure.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(int userId, string name);
    int GetExpiryMinutes();
}
