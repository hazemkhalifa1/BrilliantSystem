using FluentValidation;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");
    }
}
