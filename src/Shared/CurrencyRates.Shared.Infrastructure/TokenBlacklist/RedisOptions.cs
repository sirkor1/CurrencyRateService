namespace CurrencyRates.Shared.Infrastructure.TokenBlacklist;

public class RedisOptions
{
    public const string SectionName = "Redis";
    public string ConnectionString { get; set; } = "localhost:6379";
}
