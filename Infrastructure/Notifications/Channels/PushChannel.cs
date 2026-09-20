using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Infrastructure.Notifications.Channels;

/// <summary>
/// Push channel strategy: delegates delivery to <see cref="IFirebaseService"/>
/// which resolves the user's FCM device tokens and calls Firebase Cloud Messaging.
/// </summary>
public sealed class PushChannel : INotificationChannel
{
    private readonly IFirebaseService _firebaseService;

    public PushChannel(IFirebaseService firebaseService) => _firebaseService = firebaseService;

    public NotificationChannelType ChannelType => NotificationChannelType.Push;

    public Task SendAsync(NotificationPayload payload, CancellationToken ct = default)
        => _firebaseService.SendAsync(payload.UserId.ToString(), payload.Title, payload.Message, ct);
}
