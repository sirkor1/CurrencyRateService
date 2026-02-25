namespace CurrencyRates.Shared.Infrastructure.TokenBlacklist;

public interface ITokenBlacklist
{
    Task RevokeAsync(string jti, DateTime expiresAt);
    Task<bool> IsRevokedAsync(string jti);
}
