using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetAllCurrencies;

public class GetAllCurrenciesQueryHandler : IRequestHandler<GetAllCurrenciesQuery, Result<List<CurrencyDto>>>
{
    private readonly IFinanceDbContext _context;

    public GetAllCurrenciesQueryHandler(IFinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<CurrencyDto>>> Handle(GetAllCurrenciesQuery request, CancellationToken cancellationToken)
    {
        var currencies = await _context.Currencies
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Name = c.Name,
                Rate = c.Rate
            })
            .ToListAsync(cancellationToken);

        return Result<List<CurrencyDto>>.Success(currencies);
    }
}
