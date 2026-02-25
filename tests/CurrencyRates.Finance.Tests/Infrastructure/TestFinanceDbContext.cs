using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Tests.Infrastructure;

public class TestFinanceDbContext : DbContext, IFinanceDbContext
{
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

    public TestFinanceDbContext(DbContextOptions<TestFinanceDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserFavorite>().Ignore(uf => uf.User);
    }
}
