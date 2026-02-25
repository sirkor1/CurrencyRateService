using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.User.Application.Common.Interfaces;
using CurrencyRates.User.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.User.Application.Users.Queries.GetUserProfile;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserProfileQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found");
        }

        var userDto = new UserDto
        {
            Id = user.Id,
            Name = user.Name
        };

        return Result<UserDto>.Success(userDto);
    }
}
