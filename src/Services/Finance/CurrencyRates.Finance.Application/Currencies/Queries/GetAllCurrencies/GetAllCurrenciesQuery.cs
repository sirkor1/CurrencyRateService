using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetAllCurrencies;

public record GetAllCurrenciesQuery : IRequest<Result<List<CurrencyDto>>>;
