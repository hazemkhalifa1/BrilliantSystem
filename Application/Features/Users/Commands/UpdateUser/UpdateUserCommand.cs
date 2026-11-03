using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Users.Dtos;

namespace BrilliantSystem.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public Guid CurrentUserId { get; set; }
    public Guid EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> Roles { get; set; } = [];
}
