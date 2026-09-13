using FluentValidation;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>Synchronous validation for <see cref="PortalLoginQuery"/>.</summary>
public sealed class PortalLoginQueryValidator : AbstractValidator<PortalLoginQuery>
{
    public PortalLoginQueryValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
