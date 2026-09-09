using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace BrilliantSystem.Application.Features.Roles.Commands.CreateRole;

public sealed class CreateRoleCommandHandler : ICommandHandler<CreateRoleCommand, RoleDto>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly UserManager<Domain.Entities.ApplicationUser> _userManager;

    public CreateRoleCommandHandler(
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<Domain.Entities.ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await _roleManager.RoleExistsAsync(name))
        {
            throw new ConflictException($"Role '{name}' already exists.");
        }

        var role = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = name,
            NormalizedName = _roleManager.NormalizeKey(name),
        };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join("; ", result.Errors.Select(e => e.Description)));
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