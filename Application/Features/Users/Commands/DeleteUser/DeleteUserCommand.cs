using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Users.Commands.DeleteUser;

public sealed class DeleteUserCommand : ICommand<Unit>
{
    public Guid Id { get; set; }

    /// <summary>Id of the signed-in caller, used to block self-deletion.</summary>
    public Guid CurrentUserId { get; set; }
}