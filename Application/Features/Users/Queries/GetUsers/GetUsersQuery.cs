using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Users.Dtos;

namespace BrilliantSystem.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery : IQuery<PagedResult<UserDto>>
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}