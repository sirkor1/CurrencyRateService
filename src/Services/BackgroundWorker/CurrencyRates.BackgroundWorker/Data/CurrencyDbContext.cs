using CurrencyRates.Shared.Domain.Configurations;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.BackgroundWorker.Data;

public class CurrencyDbContext : DbContext
{
    public CurrencyDbContext(DbContextOptions<CurrencyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Currency> Currencies { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("finance_schema");
        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
        modelBuilder.Entity<Currency>().Ignore(c => c.UserFavorites);
    }
}
