using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetRoles;

public record GetRolesQuery : IQuery<List<RoleDto>>
{
    public string? Search { get; set; }
}