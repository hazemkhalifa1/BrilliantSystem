namespace BrilliantSystem.Application.Interfaces.Notifications;

/// <summary>
/// Abstraction over Firebase Cloud Messaging used by the Application layer.
/// The Infrastructure implementation owns the Firebase Admin SDK, stores
/// FCM device tokens per user and delivers push messages.
/// </summary>
public interface IFirebaseService
{
    /// <summary>Sends a push notification to all devices of the given user.</summary>
    Task SendAsync(string userId, string title, string message, CancellationToken ct = default);

    /// <summary>
    /// Registers (or re-associates) an FCM device token with a user so their
    /// devices can receive push notifications.
    /// </summary>
    Task RegisterDeviceTokenAsync(string userId, string token, string? deviceName = null, CancellationToken ct = default);
}
