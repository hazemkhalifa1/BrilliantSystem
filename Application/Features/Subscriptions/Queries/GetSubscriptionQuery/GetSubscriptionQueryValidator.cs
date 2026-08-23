using FluentValidation;

namespace BrilliantSystem.Application.Features.Subscriptions.Queries;

/// <summary>Synchronous validation for <see cref="GetSubscriptionQuery"/>.</summary>
public sealed class GetSubscriptionQueryValidator : AbstractValidator<GetSubscriptionQuery>
{
    public GetSubscriptionQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");
    }
}
