namespace BrilliantSystem.Application.Common;

/// <summary>
/// Immutable payload returned by the JWT service: the short-lived access
/// token plus the persisted refresh token and their UTC expiry times.
/// </summary>
/// <param name="UserId">Id of the user the token pair belongs to.</param>
/// <param name="AccessToken">Short-lived JWT access token.</param>
/// <param name="RefreshToken">Opaque, rotating refresh token.</param>
/// <param name="AccessTokenExpiresAtUtc">UTC expiry of the access token.</param>
/// <param name="RefreshTokenExpiresAtUtc">UTC expiry of the refresh token.</param>
public sealed record JwtToken(
    string UserId,
    string AccessToken,
    string? RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime? RefreshTokenExpiresAtUtc);
