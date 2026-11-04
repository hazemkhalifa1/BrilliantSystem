using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Users.Queries.GetUsersNames
{
    public record GetUsersNamesQuery : IQuery<List<ItemNameDto>>;

    public class GetUsersNamesQueryHandler : IQueryHandler<GetUsersNamesQuery, List<ItemNameDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetUsersNamesQueryHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<ItemNameDto>> Handle(GetUsersNamesQuery request, CancellationToken cancellationToken)
        {
            var users = await _userManager.Users.OrderBy(u => u.FullName).Select(u => new ItemNameDto
            {
                Id = u.Id,
                Name = u.FullName
            }).ToListAsync(cancellationToken);
            return users;
        }
    }
}
