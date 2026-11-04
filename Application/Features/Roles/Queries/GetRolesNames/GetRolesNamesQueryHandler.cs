using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Roles.Queries.GetRolesNames
{
    public record GetRolesNamesQuery : IQuery<List<ItemNameDto>>;

    public class GetRolesNamesQueryHandler : IQueryHandler<GetRolesNamesQuery, List<ItemNameDto>>
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        public GetRolesNamesQueryHandler(RoleManager<IdentityRole<Guid>> roleManager)
        {
            _roleManager = roleManager;
        }
        public async Task<List<ItemNameDto>> Handle(GetRolesNamesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleManager.Roles
                .OrderBy(r => r.Name)
                .Select(r => new ItemNameDto
                {
                    Id = r.Id,
                    Name = r.Name!
                })
                .ToListAsync(cancellationToken);
            return roles;
        }
    }
}
