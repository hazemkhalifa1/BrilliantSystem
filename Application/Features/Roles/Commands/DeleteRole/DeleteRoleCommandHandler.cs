using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommandHandler : ICommandHandler<DeleteRoleCommand, Unit>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public DeleteRoleCommandHandler(RoleManager<IdentityRole<Guid>> roleManager) => _roleManager = roleManager;

    public async Task<Unit> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        if (role is null)
        {
            throw new NotFoundException(nameof(IdentityRole<Guid>), request.Id);
        }

        if (role.Name == global::BrilliantSystem.Domain.Common.Roles.Admin)
        {
            throw new ConflictException("The Admin role is system-protected and cannot be deleted.");
        }

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return Unit.Value;
    }
}