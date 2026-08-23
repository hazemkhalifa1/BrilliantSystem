using FluentValidation;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

/// <summary>Synchronous validation for <see cref="UpdateSubscriptionCommand"/>.</summary>
public sealed class UpdateSubscriptionCommandValidator : AbstractValidator<UpdateSubscriptionCommand>
{
    public UpdateSubscriptionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");
    }
}
