using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Users.Commands.ResetPassword;

public sealed class ResetUserPasswordCommand : ICommand<Unit>
{
    public Guid Id { get; set; }
    public string NewPassword { get; set; } = string.Empty;
}