using CurrencyRates.Shared.Contracts.DTOs;
using CurrencyRates.Shared.Infrastructure.Authentication;
using CurrencyRates.User.Application.Common.Interfaces;
using CurrencyRates.User.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.User.Application.Users.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<JwtTokenResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<JwtTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Name == request.Name, cancellationToken);

        if (user == null)
        {
            return Result<JwtTokenResponse>.Failure("Invalid credentials");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.Password))
        {
            return Result<JwtTokenResponse>.Failure("Invalid credentials");
        }

        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Name);
        var expiryMinutes = _jwtTokenGenerator.GetExpiryMinutes();

        var response = new JwtTokenResponse
        {
            Token = token,
            ExpiresIn = expiryMinutes * 60
        };

        return Result<JwtTokenResponse>.Success(response);
    }
}
