using FluentValidation;

namespace BrilliantSystem.Application.Features.Auth.Commands;

/// <summary>
/// Synchronous validation for <see cref="RegisterCommand"/>. Runs in the
/// MediatR pipeline before the handler, so invalid requests never reach
/// the database. Async/unique checks (e.g. "email already registered")
/// are intentionally left to the handler which owns the UserManager.
/// </summary>
public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w]).{8,}")
            .WithMessage("Password must be at least 8 characters and contain an uppercase letter, a lowercase letter, a digit and a special character.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");
    }
}
