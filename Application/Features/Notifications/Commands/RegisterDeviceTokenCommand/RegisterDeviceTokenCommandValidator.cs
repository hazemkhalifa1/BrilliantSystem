using FluentValidation;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>Synchronous validation for <see cref="RegisterDeviceTokenCommand"/>.</summary>
public sealed class RegisterDeviceTokenCommandValidator : AbstractValidator<RegisterDeviceTokenCommand>
{
    public RegisterDeviceTokenCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("The authenticated user could not be resolved.");

        RuleFor(x => x.DeviceToken)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.DeviceName)
            .MaximumLength(100);
    }
}
