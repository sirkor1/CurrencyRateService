using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Common.Interfaces;

public interface IFinanceDbContext
{
    DbSet<Currency> Currencies { get; }
    DbSet<UserFavorite> UserFavorites { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
