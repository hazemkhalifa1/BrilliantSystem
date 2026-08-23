using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Auth.Responses;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>
/// CQRS query that exchanges an expired access token for a new pair by
/// presenting a still-valid refresh token.
/// </summary>
public sealed class RefreshTokenQuery : IQuery<AuthResponse>
{
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>Optional; populated by the controller from the caller's IP.</summary>
    public string? IpAddress { get; set; }
}
