using FluentValidation;

namespace BrilliantSystem.Application.Features.Auth.Queries;

/// <summary>Synchronous validation for <see cref="LoginQuery"/>.</summary>
public sealed class LoginQueryValidator : AbstractValidator<LoginQuery>
{
    public LoginQueryValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
