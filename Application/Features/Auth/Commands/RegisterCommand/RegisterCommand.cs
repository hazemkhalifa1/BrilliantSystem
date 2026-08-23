using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Auth.Responses;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>
/// CQRS command that creates a new user account and returns the
/// access token + refresh token pair so the client can be signed in
/// immediately after registration.
/// </summary>
public sealed class RegisterCommand : ICommand<AuthResponse>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}
