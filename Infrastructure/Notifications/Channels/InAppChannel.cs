using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Infrastructure.Notifications.Channels;

/// <summary>
/// In-app channel strategy: persists a <see cref="Notification"/> entity so
/// it shows up in the user's in-app notification list. Always-on.
/// </summary>
public sealed class InAppChannel : INotificationChannel
{
    private readonly IUnitOfWork _unitOfWork;

    public InAppChannel(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public NotificationChannelType ChannelType => NotificationChannelType.InApp;

    public async Task SendAsync(NotificationPayload payload, CancellationToken ct = default)
    {
        if (!Guid.TryParse(payload.UserId.ToString(), out var userId))
        {
            return;
        }

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = payload.Title,
            Message = payload.Message,
        };

        await _unitOfWork.Repository<Notification>().AddAsync(notification, ct);
        await _unitOfWork.CompleteAsync(ct);
    }
}
