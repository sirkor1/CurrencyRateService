using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.Application.Common.Models;
using MediatR;

namespace CurrencyRates.User.Application.Users.Queries.GetUserProfile;

public record GetUserProfileQuery(int UserId) : IRequest<Result<UserDto>>;
