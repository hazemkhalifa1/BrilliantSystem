using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommand : ICommand<Unit>
{
    public Guid Id { get; set; }
}