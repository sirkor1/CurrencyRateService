namespace CurrencyRates.Shared.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();
}
