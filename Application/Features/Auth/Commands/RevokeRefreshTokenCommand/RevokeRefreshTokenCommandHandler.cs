using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using MediatR;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>
/// Revokes the supplied refresh token so it can no longer be used to
/// obtain new access tokens.
/// </summary>
public sealed class RevokeRefreshTokenCommandHandler : ICommandHandler<RevokeRefreshTokenCommand, Unit>
{
    private readonly IJwtTokenService _jwtTokenService;

    public RevokeRefreshTokenCommandHandler(IJwtTokenService jwtTokenService)
        => _jwtTokenService = jwtTokenService;

    public async Task<Unit> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
        return Unit.Value;
    }
}
