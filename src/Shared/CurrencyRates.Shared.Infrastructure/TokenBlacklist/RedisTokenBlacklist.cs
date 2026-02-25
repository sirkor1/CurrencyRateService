using StackExchange.Redis;

namespace CurrencyRates.Shared.Infrastructure.TokenBlacklist;

public class RedisTokenBlacklist : ITokenBlacklist
{
    private readonly IConnectionMultiplexer _redis;

    public RedisTokenBlacklist(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task RevokeAsync(string jti, DateTime expiresAt)
    {
        var ttl = expiresAt - DateTime.UtcNow;
        if (ttl <= TimeSpan.Zero)
            return;

        var db = _redis.GetDatabase();
        await db.StringSetAsync(Key(jti), 1, ttl);
    }

    public async Task<bool> IsRevokedAsync(string jti)
    {
        var db = _redis.GetDatabase();
        return await db.KeyExistsAsync(Key(jti));
    }

    private static string Key(string jti) => $"revoked:{jti}";
}
