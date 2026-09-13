using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Interfaces;

/// <summary>
/// Abstraction over the JWT token generation/refresh pipeline.
/// Implemented by the Infrastructure layer; consumed by Application
/// handlers so they stay free of infrastructure concerns.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Issues a fresh access token + persisted refresh token for a user.
    /// </summary>
    Task<JwtToken> GenerateTokensAsync(
        ApplicationUser user,
        string? createdByIp = null,
        CancellationToken cancellationToken = default);

    Task<JwtToken> GeneratePortalTokensAsync(
        Employee employee,
        string? createdByIp = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a refresh token, revokes it (rotation) and issues a new
    /// access token + refresh token pair for the same user.
    /// </summary>
    Task<JwtToken> RefreshAccessTokenAsync(
        string refreshToken,
        string? createdByIp = null,
        CancellationToken cancellationToken = default);

    /// <summary>Revokes a refresh token (logout), making it unusable.</summary>
    Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}
