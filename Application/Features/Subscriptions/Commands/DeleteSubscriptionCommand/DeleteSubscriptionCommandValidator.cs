using FluentValidation;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class DeleteSubscriptionCommandValidator : AbstractValidator<DeleteSubscriptionCommand>
{
    public DeleteSubscriptionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");
    }
}
