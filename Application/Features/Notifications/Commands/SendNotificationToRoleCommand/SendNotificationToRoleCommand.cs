using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Admin-only command that broadcasts a notification to every member of a
/// role through their eligible channels (via <c>INotificationService</c>).
/// </summary>
public sealed class SendNotificationToRoleCommand : ICommand<Unit>
{
    public string Role { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
