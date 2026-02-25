using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetUserFavoriteCurrencies;

public class GetUserFavoriteCurrenciesQueryHandler : IRequestHandler<GetUserFavoriteCurrenciesQuery, Result<List<CurrencyDto>>>
{
    private readonly IFinanceDbContext _context;

    public GetUserFavoriteCurrenciesQueryHandler(IFinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<CurrencyDto>>> Handle(GetUserFavoriteCurrenciesQuery request, CancellationToken cancellationToken)
    {
        var favoriteCurrencies = await _context.UserFavorites
            .Where(uf => uf.UserId == request.UserId)
            .Include(uf => uf.Currency)
            .Select(uf => new CurrencyDto
            {
                Id = uf.Currency.Id,
                Name = uf.Currency.Name,
                Rate = uf.Currency.Rate
            })
            .ToListAsync(cancellationToken);

        return Result<List<CurrencyDto>>.Success(favoriteCurrencies);
    }
}
