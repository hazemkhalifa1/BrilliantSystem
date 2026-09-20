using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Users.Dtos;

namespace BrilliantSystem.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand : ICommand<UserDto>
{
    public Guid Id { get; set; }

    /// <summary>Id of the signed-in caller, used to protect the current session.</summary>
    public Guid CurrentUserId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> Roles { get; set; } = [];
}