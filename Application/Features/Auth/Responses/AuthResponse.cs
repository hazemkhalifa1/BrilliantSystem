using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Auth.Responses;

/// <summary>
/// Response returned by the authentication endpoints (register / login / refresh-token).
/// Manual mapping (no AutoMapper) lives in <see cref="MapToResponse"/>.
/// </summary>
public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime AccessTokenExpiresAtUtc { get; set; }

    public DateTime RefreshTokenExpiresAtUtc { get; set; }

    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Manual projection from the <see cref="JwtToken"/> produced by the token
    /// service. Kept as a static method on the response so mapping rules live
    /// next to the DTO — no AutoMapper needed.
    /// </summary>
    public static AuthResponse MapToResponse(JwtToken token) => new()
    {
        UserId = token.UserId,
        AccessToken = token.AccessToken,
        RefreshToken = token.RefreshToken,
        AccessTokenExpiresAtUtc = token.AccessTokenExpiresAtUtc,
        RefreshTokenExpiresAtUtc = token.RefreshTokenExpiresAtUtc ?? DateTime.UtcNow.AddMinutes(30),
    };
}
