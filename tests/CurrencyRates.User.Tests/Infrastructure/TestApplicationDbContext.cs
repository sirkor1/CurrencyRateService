using CurrencyRates.User.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using DomainUser = CurrencyRates.Shared.Domain.Entities.User;

namespace CurrencyRates.User.Tests.Infrastructure;

public class TestApplicationDbContext : DbContext, IApplicationDbContext
{
    public DbSet<DomainUser> Users => Set<DomainUser>();

    public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options) : base(options) { }
}
