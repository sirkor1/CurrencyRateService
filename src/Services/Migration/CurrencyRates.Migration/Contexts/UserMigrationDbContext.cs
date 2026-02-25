using CurrencyRates.Shared.Domain.Configurations;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Migration.Contexts;

public class UserMigrationDbContext : DbContext
{
    public UserMigrationDbContext(DbContextOptions<UserMigrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("user_schema");
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.Entity<User>().Ignore(u => u.Favorites);
    }
}
