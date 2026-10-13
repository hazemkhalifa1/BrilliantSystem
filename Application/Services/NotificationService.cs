using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Services;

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

    public async Task SendToUserAsync(Guid userId, string title, string message, CancellationToken ct = default)
    {
        // Guard against malformed or non-existent users.
        if (await _userManager.FindByIdAsync(userId.ToString()) is null)
        {
            return;
        }

        // Resolve (and lazily create) the user's subscription preferences.
        var subscription = await _unitOfWork.Repository<NotificationSubscription>()
            .SingleOrDefaultAsync(s => s.UserId == userId, ct);

        if (subscription is null)
        {
            subscription = new NotificationSubscription
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                IsEmailEnabled = false,
                IsPushEnabled = false,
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
            await SendToUserAsync(user.Id, title, message, ct);
        }
    }


    private static bool IsEligible(INotificationChannel channel, NotificationSubscription subscription)
        => channel.ChannelType switch
        {
            NotificationChannelType.InApp => true,
            NotificationChannelType.Email => subscription.IsEmailEnabled,
            NotificationChannelType.Push => subscription.IsPushEnabled,
            _ => true,
        };

    public async Task SendToDepartmentAsync(Guid DepartmentId, string title, string message, CancellationToken ct = default)
    {
        var usersInDepartment = await _unitOfWork.Repository<Employee>().Query(e => e.DepartmentId == DepartmentId && e.ApplicationUserId.HasValue).Select(e => e.ApplicationUserId).ToListAsync(ct);
        foreach (var userId in usersInDepartment)
        {
            await SendToUserAsync(userId.Value, title, message, ct);
        }
    }

    public ValueTask DisposeAsync()
    {
        _unitOfWork.DisposeAsync();
        _userManager.Dispose();
        return ValueTask.CompletedTask;
    }
}
