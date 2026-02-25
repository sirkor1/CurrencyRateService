using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Favorites.Commands.RemoveFavorite;

public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, Result>
{
    private readonly IFinanceDbContext _context;

    public RemoveFavoriteCommandHandler(IFinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var favorite = await _context.UserFavorites
            .FirstOrDefaultAsync(uf => uf.UserId == request.UserId && uf.CurrencyId == request.CurrencyId, cancellationToken);

        if (favorite == null)
        {
            return Result.Failure("Favorite not found");
        }

        _context.UserFavorites.Remove(favorite);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
