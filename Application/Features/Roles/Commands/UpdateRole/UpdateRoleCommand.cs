using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;

namespace BrilliantSystem.Application.Features.Roles.Commands.UpdateRole;

public record UpdateRoleCommand : ICommand<RoleDto>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> PermissionNames { get; set; } = [];
}