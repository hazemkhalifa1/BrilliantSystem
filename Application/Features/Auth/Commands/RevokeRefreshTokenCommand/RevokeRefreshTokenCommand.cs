using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>
/// CQRS command that revokes a refresh token (logout), making it unusable
/// for future refreshes. The unit type (MediatR.Unit) is returned as
/// <c>TResponse</c> because there is no meaningful payload to produce.
/// </summary>
public sealed class RevokeRefreshTokenCommand : ICommand<Unit>
{
    public string RefreshToken { get; set; } = string.Empty;
}
