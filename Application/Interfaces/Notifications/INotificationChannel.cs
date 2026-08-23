using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Interfaces.Notifications;

/// <summary>
/// Strategy abstraction for a single notification delivery channel.
/// Every channel (InApp / Email / Push) implements this interface and
/// exposes which channel type it handles via <see cref="ChannelType"/>.
/// The orchestrating <see cref="INotificationService"/> injects
/// <c>IEnumerable&lt;INotificationChannel&gt;</c> and decides at runtime
/// which strategies to execute.
/// </summary>
public interface INotificationChannel
{
    /// <summary>Identifies which channel this strategy implements.</summary>
    NotificationChannelType ChannelType { get; }

    /// <summary>Delivers the payload through this channel.</summary>
    Task SendAsync(NotificationPayload payload, CancellationToken ct = default);
}
