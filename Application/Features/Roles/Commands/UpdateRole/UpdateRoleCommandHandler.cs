using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace BrilliantSystem.Application.Features.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommandHandler : ICommandHandler<UpdateRoleCommand, RoleDto>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly UserManager<Domain.Entities.ApplicationUser> _userManager;

    public UpdateRoleCommandHandler(
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<Domain.Entities.ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        if (role is null)
        {
            throw new NotFoundException(nameof(IdentityRole<Guid>), request.Id);
        }

        if (role.Name == global::BrilliantSystem.Domain.Common.Roles.Admin)
        {
            throw new ConflictException("The Admin role is system-protected and cannot be modified.");
        }

        var newName = request.Name.Trim();
        if (!string.Equals(role.Name, newName, StringComparison.OrdinalIgnoreCase))
        {
            if (await _roleManager.RoleExistsAsync(newName))
            {
                throw new ConflictException($"Role '{newName}' already exists.");
            }

            var renameResult = await _roleManager.SetRoleNameAsync(role, newName);
            if (!renameResult.Succeeded)
            {
                throw new ConflictException(string.Join("; ", renameResult.Errors.Select(e => e.Description)));
            }
        }

        // Replace every permission claim with the requested set.
        var existingClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in existingClaims.Where(c => c.Type == Permissions.ClaimType))
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in DistinctValidPermissions(request.PermissionNames))
        {
            await _roleManager.AddClaimAsync(role, new Claim(Permissions.ClaimType, permission));
        }

        var users = await _userManager.GetUsersInRoleAsync(role.Name!);

        return new RoleDto { Id = role.Id, Name = role.Name!, IsSystem = false, UserCount = users.Count };
    }

    private static IEnumerable<string> DistinctValidPermissions(IEnumerable<string> names)
        => names
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim())
            .Where(Permissions.Exists)
            .Distinct(StringComparer.OrdinalIgnoreCase);
}