using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Auth.Responses;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>
/// CQRS query that authenticates credentials and returns a new
/// access token + refresh token pair. Read-only from the caller's
/// perspective (side effects are confined to token persistence).
/// </summary>
public sealed class PortalLoginQuery : IQuery<AuthResponse>
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
