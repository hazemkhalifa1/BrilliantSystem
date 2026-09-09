using BrilliantSystem.Domain.Common;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Roles.Commands.UpdateRole;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);

        RuleForEach(x => x.PermissionNames)
            .Must(p => Permissions.Exists(p))
            .WithMessage("Unknown permission '{PropertyValue}'.");
    }
}