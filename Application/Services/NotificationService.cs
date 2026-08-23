using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Services;

/// <summary>
/// Default implementation of <see cref="INotificationService"/>.
///
/// Strategy Pattern in action: all registered <see cref="INotificationChannel"/>
/// strategies are injected as <c>IEnumerable&lt;INotificationChannel&gt;</c> and
/// each is executed only when it is eligible for the target user:
///
///  - InApp: always delivered, regardless of subscription.
///  - Email: only when the user's subscription has IsEmailEnabled = true.
///  - Push:  only when the user's subscription has IsPushEnabled = true.
/// </summary>
public sealed class NotificationService : INotificationService
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationService(
        IEnumerable<INotificationChannel> channels,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
    {
        _channels = channels;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task SendToUserAsync(string userId, string title, string message, CancellationToken ct = default)
    {
        // Guard against malformed or non-existent users.
        if (!Guid.TryParse(userId, out var userIdGuid) ||
            await _userManager.FindByIdAsync(userId) is null)
        {
            return;
        }

        // Resolve (and lazily create) the user's subscription preferences.
        var subscription = await _unitOfWork.Repository<NotificationSubscription>()
            .SingleOrDefaultAsync(s => s.UserId == userIdGuid, ct);

        if (subscription is null)
        {
            subscription = new NotificationSubscription
            {
                Id = Guid.NewGuid(),
                UserId = userIdGuid,
                IsEmailEnabled = true,
                IsPushEnabled = true,
            };

            await _unitOfWork.Repository<NotificationSubscription>().AddAsync(subscription, ct);
            await _unitOfWork.CompleteAsync(ct);
        }

        var payload = new NotificationPayload { UserId = userId, Title = title, Message = message };

        // Run every strategy that is eligible for this user.
        foreach (var channel in _channels)
        {
            if (IsEligible(channel, subscription))
            {
                await channel.SendAsync(payload, ct);
            }
        }
    }

    public async Task SendToRoleAsync(string role, string title, string message, CancellationToken ct = default)
    {
        var users = await _userManager.GetUsersInRoleAsync(role);

        foreach (var user in users)
        {
            await SendToUserAsync(user.Id.ToString(), title, message, ct);
        }
    }

    /// <summary>
    /// Eligibility rules: InApp is always allowed; Email/Push respect the
    /// subscription flags. If the strategy set is extended with a new channel
    /// type it must be added here (or default to "always on").
    /// </summary>
    private static bool IsEligible(INotificationChannel channel, NotificationSubscription subscription)
        => channel.ChannelType switch
        {
            NotificationChannelType.InApp => true,
            NotificationChannelType.Email => subscription.IsEmailEnabled,
            NotificationChannelType.Push => subscription.IsPushEnabled,
            _ => true,
        };
}
