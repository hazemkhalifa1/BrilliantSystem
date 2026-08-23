using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Notifications.Responses;

namespace BrilliantSystem.Application.Features.Notifications.Queries;

/// <summary>
/// Returns the authenticated user's in-app notifications, newest first.
/// </summary>
public sealed class GetUserNotificationsQuery : IQuery<IReadOnlyList<NotificationResponse>>
{
    /// <summary>Populated by the controller from the authenticated user's claims.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Maximum number of notifications to return.</summary>
    public int Limit { get; set; } = 50;
}
