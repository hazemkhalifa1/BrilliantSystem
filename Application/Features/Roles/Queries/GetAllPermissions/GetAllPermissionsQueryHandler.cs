using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Domain.Common;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetAllPermissions;

public sealed class GetAllPermissionsQueryHandler : IQueryHandler<GetAllPermissionsQuery, List<PermissionGroupDto>>
{
    public Task<List<PermissionGroupDto>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
    {
        var groups = Permissions.Groups
            .Select(g => new PermissionGroupDto
            {
                Key = g.Key,
                DisplayName = g.DisplayName,
                Permissions = g.Permissions.Select(p => p.Name).ToList(),
            })
            .ToList();

        return Task.FromResult(groups);
    }
}