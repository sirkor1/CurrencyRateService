using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetCurrencyById;

public record GetCurrencyByIdQuery(int Id) : IRequest<Result<CurrencyDto>>;
