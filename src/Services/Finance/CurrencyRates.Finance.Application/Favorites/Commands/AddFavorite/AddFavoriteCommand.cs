using CurrencyRates.Finance.Application.Common.Models;
using MediatR;

namespace CurrencyRates.Finance.Application.Favorites.Commands.AddFavorite;

public record AddFavoriteCommand(int UserId, int CurrencyId) : IRequest<Result>;
