using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Users.Dtos;

namespace BrilliantSystem.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery : IQuery<UserDto>
{
    public Guid Id { get; set; }
}