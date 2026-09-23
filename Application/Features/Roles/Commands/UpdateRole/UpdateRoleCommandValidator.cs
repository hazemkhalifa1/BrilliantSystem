using BrilliantSystem.Domain.Common;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);

        // Allow legacy permissions that were removed from Groups but may still be stored in DB.
        RuleForEach(x => x.PermissionNames)
            .Must(p => Permissions.Exists(p) || IsLegacy(p))
            .WithMessage("Unknown permission '{PropertyValue}'.");
    }

    private static bool IsLegacy(string p) =>
        p.StartsWith("Administration.Notifications.", StringComparison.OrdinalIgnoreCase) ||
        p.StartsWith("LeaveRequests.", StringComparison.OrdinalIgnoreCase);
}
