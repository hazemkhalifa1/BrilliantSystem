using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Marks a single in-app notification as read. The authenticated user id is
/// enforced so a user can only mark their own notifications.
/// </summary>
public sealed class MarkNotificationAsReadCommand : ICommand<Unit>
{
    public Guid NotificationId { get; set; }

    /// <summary>Populated by the controller from the authenticated user's claims.</summary>
    public string UserId { get; set; } = string.Empty;
}
