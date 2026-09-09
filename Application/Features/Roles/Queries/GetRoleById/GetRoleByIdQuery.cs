using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetRoleById;

public record GetRoleByIdQuery : IQuery<RoleDetailsDto>
{
    public Guid Id { get; set; }
}