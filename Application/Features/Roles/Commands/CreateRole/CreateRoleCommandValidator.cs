using BrilliantSystem.Domain.Common;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Roles.Commands.CreateRole;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);

        RuleForEach(x => x.PermissionNames)
            .Must(p => Permissions.Exists(p))
            .WithMessage("Unknown permission '{PropertyValue}'.");
    }
}