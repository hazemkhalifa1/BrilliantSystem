using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetRoles;

public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public GetRolesQueryHandler(
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<List<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var query = _roleManager.Roles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(r => r.Name!.Contains(search));
        }

        var roles = await query.OrderBy(r => r.Name).ToListAsync(cancellationToken);

        var result = new List<RoleDto>(roles.Count);
        foreach (var role in roles)
        {
            IList<ApplicationUser> users = await _userManager.GetUsersInRoleAsync(role.Name!);
            result.Add(new RoleDto
            {
                Id = role.Id,
                Name = role.Name!,
                IsSystem = role.Name == global::BrilliantSystem.Domain.Common.Roles.Admin,
                UserCount = users.Count,
            });
        }

        return result;
    }
}