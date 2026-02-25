namespace CurrencyRates.Shared.Domain.Entities;

public class UserFavorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CurrencyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Currency Currency { get; set; } = null!;
}
