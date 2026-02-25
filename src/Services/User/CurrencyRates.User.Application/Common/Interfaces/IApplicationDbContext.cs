using Microsoft.EntityFrameworkCore;
using DomainUser = CurrencyRates.Shared.Domain.Entities.User;

namespace CurrencyRates.User.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<DomainUser> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
