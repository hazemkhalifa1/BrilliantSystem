namespace BrilliantSystem.Application.Interfaces.Notifications;

/// <summary>
/// The neutral payload passed through the notification channel strategies.
/// Channels receive exactly this data and decide how to deliver it.
/// </summary>
public class NotificationPayload
{
    public string UserId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
