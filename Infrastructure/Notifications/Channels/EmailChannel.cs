using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Infrastructure.Notifications.Channels;

/// <summary>
/// E-mail channel strategy: resolves the recipient's address from the user
/// id and delegates delivery to <see cref="IEmailService"/>.
/// </summary>
public sealed class EmailChannel : INotificationChannel
{
    private readonly IEmailService _emailService;
    private readonly UserManager<ApplicationUser> _userManager;

    public EmailChannel(IEmailService emailService, UserManager<ApplicationUser> userManager)
    {
        _emailService = emailService;
        _userManager = userManager;
    }

    public NotificationChannelType ChannelType => NotificationChannelType.Email;

    public async Task SendAsync(NotificationPayload payload, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(payload.UserId.ToString());
        if (user?.Email is null)
        {
            return;
        }

        await _emailService.SendAsync(user.Email, payload.Title, payload.Message, ct);
    }
}
