using CurrencyRates.Shared.Infrastructure.TokenBlacklist;
using CurrencyRates.User.Application.Common.Models;
using MediatR;

namespace CurrencyRates.User.Application.Users.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly ITokenBlacklist _tokenBlacklist;

    public LogoutCommandHandler(ITokenBlacklist tokenBlacklist)
    {
        _tokenBlacklist = tokenBlacklist;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await _tokenBlacklist.RevokeAsync(request.Jti, request.ExpiresAt);
        return Result.Success();
    }
}
