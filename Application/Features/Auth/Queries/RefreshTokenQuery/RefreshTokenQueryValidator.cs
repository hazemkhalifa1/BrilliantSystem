using FluentValidation;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>Synchronous validation for <see cref="RefreshTokenQuery"/>.</summary>
public sealed class RefreshTokenQueryValidator : AbstractValidator<RefreshTokenQuery>
{
    public RefreshTokenQueryValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("A refresh token is required.");
    }
}
