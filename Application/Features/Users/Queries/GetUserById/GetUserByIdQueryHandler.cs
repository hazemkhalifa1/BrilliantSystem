using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Users.Dtos;
using BrilliantSystem.Application.Features.Users.Queries.GetUsers;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetUserByIdQueryHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.Id);
        }

        var roles = await _userManager.GetRolesAsync(user);
        return GetUsersQueryHandler.ToDto(user, roles);
    }
}