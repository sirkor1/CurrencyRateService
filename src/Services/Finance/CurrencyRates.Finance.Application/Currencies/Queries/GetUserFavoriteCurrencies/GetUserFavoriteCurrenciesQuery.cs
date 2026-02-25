using CurrencyRates.Finance.Application.Common.Models;
using CurrencyRates.Shared.Contracts.DTOs;
using MediatR;

namespace CurrencyRates.Finance.Application.Currencies.Queries.GetUserFavoriteCurrencies;

public record GetUserFavoriteCurrenciesQuery(int UserId) : IRequest<Result<List<CurrencyDto>>>;
