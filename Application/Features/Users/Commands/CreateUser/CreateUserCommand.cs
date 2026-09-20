using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Users.Dtos;

namespace BrilliantSystem.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand : ICommand<UserDto>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public List<string> Roles { get; set; } = [];
}