using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetRoleById;

public sealed class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleDetailsDto>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public GetRoleByIdQueryHandler(RoleManager<IdentityRole<Guid>> roleManager) => _roleManager = roleManager;

    public async Task<RoleDetailsDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        if (role is null)
        {
            throw new NotFoundException(nameof(IdentityRole<Guid>), request.Id);
        }

        var claims = await _roleManager.GetClaimsAsync(role);

        return new RoleDetailsDto
        {
            Id = role.Id,
            Name = role.Name!,
            IsSystem = role.Name == global::BrilliantSystem.Domain.Common.Roles.Admin,
            Permissions = claims
                .Where(c => c.Type == Permissions.ClaimType)
                .Select(c => c.Value)
                .OrderBy(v => v)
                .ToList(),
        };
    }
}