using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetAllPermissions;

public record GetAllPermissionsQuery : IQuery<List<PermissionGroupDto>>;