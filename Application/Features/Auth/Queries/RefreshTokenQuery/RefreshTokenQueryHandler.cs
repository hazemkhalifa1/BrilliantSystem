using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Auth.Responses;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>
/// Validates and rotates the supplied refresh token. The old token is
/// revoked and a brand-new pair is returned; any reuse of a rotated token
/// is detected and rejected by the token service.
/// </summary>
public sealed class RefreshTokenQueryHandler : IQueryHandler<RefreshTokenQuery, AuthResponse>
{
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenQueryHandler(IJwtTokenService jwtTokenService)
        => _jwtTokenService = jwtTokenService;

    public async Task<AuthResponse> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
    {
        var token = await _jwtTokenService.RefreshAccessTokenAsync(
            request.RefreshToken,
            request.IpAddress,
            cancellationToken);

        return AuthResponse.MapToResponse(token);
    }
}
