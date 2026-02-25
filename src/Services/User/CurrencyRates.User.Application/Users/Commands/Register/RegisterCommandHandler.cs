using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.User.Application.Common.Interfaces;
using CurrencyRates.User.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.User.Application.Users.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Name == request.Name, cancellationToken);

        if (existingUser != null)
        {
            return Result<UserDto>.Failure("User with this name already exists");
        }

        var user = new CurrencyRates.Shared.Domain.Entities.User
        {
            Name = request.Name,
            Password = _passwordHasher.HashPassword(request.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var userDto = new UserDto
        {
            Id = user.Id,
            Name = user.Name
        };

        return Result<UserDto>.Success(userDto);
    }
}
