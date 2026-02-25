using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.Application.Common.Models;
using MediatR;

namespace CurrencyRates.User.Application.Users.Commands.Login;

public record LoginCommand(string Name, string Password) : IRequest<Result<JwtTokenResponse>>;
