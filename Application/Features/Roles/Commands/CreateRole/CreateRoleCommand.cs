using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;

namespace BrilliantSystem.Application.Features.Roles.Commands.CreateRole;

public record CreateRoleCommand : ICommand<RoleDto>
{
    public string Name { get; set; } = string.Empty;
    public List<string> PermissionNames { get; set; } = [];
}