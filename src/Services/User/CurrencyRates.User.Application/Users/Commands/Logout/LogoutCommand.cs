using CurrencyRates.User.Application.Common.Models;
using MediatR;

namespace CurrencyRates.User.Application.Users.Commands.Logout;

public record LogoutCommand(string Jti, DateTime ExpiresAt) : IRequest<Result>;