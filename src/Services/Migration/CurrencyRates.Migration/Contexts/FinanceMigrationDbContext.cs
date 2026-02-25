using CurrencyRates.Shared.Domain.Configurations;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Migration.Contexts;

public class FinanceMigrationDbContext : DbContext
{
    public FinanceMigrationDbContext(DbContextOptions<FinanceMigrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Currency> Currencies { get; set; } = null!;
    public DbSet<UserFavorite> UserFavorites { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("finance_schema");
        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
        modelBuilder.ApplyConfiguration(new FinanceUserFavoriteConfiguration());
    }
}
