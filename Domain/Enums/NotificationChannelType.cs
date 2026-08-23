namespace BrilliantSystem.Domain.Enums;

/// <summary>
/// The delivery channels a notification can be sent through.
/// Each channel has a dedicated <c>INotificationChannel</c> strategy
/// implementation in the Infrastructure layer.
/// </summary>
public enum NotificationChannelType
{
    /// <summary>Persisted to the DB and shown in-app. Always on, cannot be disabled.</summary>
    InApp = 0,

    /// <summary>Delivered as an e-mail through <c>IEmailService</c>.</summary>
    Email = 1,

    /// <summary>Delivered as a push notification through Firebase FCM.</summary>
    Push = 2,
}
