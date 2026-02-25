using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Favorites.Commands.AddFavorite;

public class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, Result>
{
    private readonly IFinanceDbContext _context;

    public AddFavoriteCommandHandler(IFinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyExists = await _context.Currencies
            .AnyAsync(c => c.Id == request.CurrencyId, cancellationToken);

        if (!currencyExists)
        {
            return Result.Failure("Currency not found");
        }

        var favoriteExists = await _context.UserFavorites
            .AnyAsync(uf => uf.UserId == request.UserId && uf.CurrencyId == request.CurrencyId, cancellationToken);

        if (favoriteExists)
        {
            return Result.Failure("Currency is already in favorites");
        }

        var userFavorite = new UserFavorite
        {
            UserId = request.UserId,
            CurrencyId = request.CurrencyId,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserFavorites.Add(userFavorite);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
