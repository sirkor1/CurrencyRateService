using CurrencyRates.Finance.Application.Common.Models;
using MediatR;

namespace CurrencyRates.Finance.Application.Favorites.Commands.RemoveFavorite;

public record RemoveFavoriteCommand(int UserId, int CurrencyId) : IRequest<Result>;
