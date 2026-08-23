using FluentValidation;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>Synchronous validation for <see cref="RevokeRefreshTokenCommand"/>.</summary>
public sealed class RevokeRefreshTokenCommandValidator : AbstractValidator<RevokeRefreshTokenCommand>
{
    public RevokeRefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("A refresh token is required.");
    }
}
