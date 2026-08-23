using FluentValidation;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>Synchronous validation for <see cref="SendNotificationToRoleCommand"/>.</summary>
public sealed class SendNotificationToRoleCommandValidator : AbstractValidator<SendNotificationToRoleCommand>
{
    public SendNotificationToRoleCommandValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Message)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
