using FluentValidation;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>Synchronous validation for <see cref="MarkNotificationAsReadCommand"/>.</summary>
public sealed class MarkNotificationAsReadCommandValidator : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadCommandValidator()
    {
        RuleFor(x => x.NotificationId)
            .NotEmpty()
            .WithMessage("A notification id is required.");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");
    }
}
