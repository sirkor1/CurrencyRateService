using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetCurrencyById;

public class GetCurrencyByIdQueryHandler : IRequestHandler<GetCurrencyByIdQuery, Result<CurrencyDto>>
{
    private readonly IFinanceDbContext _context;

    public GetCurrencyByIdQueryHandler(IFinanceDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CurrencyDto>> Handle(GetCurrencyByIdQuery request, CancellationToken cancellationToken)
    {
        var currency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (currency == null)
        {
            return Result<CurrencyDto>.Failure("Currency not found");
        }

        var currencyDto = new CurrencyDto
        {
            Id = currency.Id,
            Name = currency.Name,
            Rate = currency.Rate
        };

        return Result<CurrencyDto>.Success(currencyDto);
    }
}
