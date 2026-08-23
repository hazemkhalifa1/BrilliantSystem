using FluentValidation;

namespace BrilliantSystem.Application.Features.Notifications.Queries;

/// <summary>Synchronous validation for <see cref="GetUserNotificationsQuery"/>.</summary>
public sealed class GetUserNotificationsQueryValidator : AbstractValidator<GetUserNotificationsQuery>
{
    public GetUserNotificationsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 200)
            .WithMessage("Limit must be between 1 and 200.");
    }
}
