using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.Application.Common.Models;
using MediatR;

namespace CurrencyRates.User.Application.Users.Commands.Register;

public record RegisterCommand(string Name, string Password) : IRequest<Result<UserDto>>;
