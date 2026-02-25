using CurrencyRates.Shared.Domain.Configurations;
using CurrencyRates.User.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using DomainUser = CurrencyRates.Shared.Domain.Entities.User;

namespace CurrencyRates.User.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<DomainUser> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("user_schema");
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}
