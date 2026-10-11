using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Application.Services;
using BrilliantSystem.Infrastructure.Notifications.Channels;
using BrilliantSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BrilliantSystem.Infrastructure.Extensions;

/// <summary>
/// Registers the notification subsystem:
///
///  - The three channel strategies (InApp / Email / Push) as the same
///    <see cref="INotificationChannel"/> service — DI resolves them all as
///    <c>IEnumerable&lt;INotificationChannel&gt;</c> (Strategy Pattern).
///  - The orchestrating <see cref="INotificationService"/>.
///  - The concrete <see cref="IFirebaseService"/> (FCM) and <see cref="IEmailService"/>.
/// </summary>
public static class NotificationServiceExtensions
{
    public static IServiceCollection AddNotificationServices(this IServiceCollection services)
    {
        services.AddScoped<INotificationChannel, InAppChannel>();
        // Email channel disabled (stops all outgoing SMTP e-mails). Re-enable by
        // restoring the line below.
        // services.AddScoped<INotificationChannel, EmailChannel>();
        services.AddScoped<INotificationChannel, PushChannel>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFirebaseService, FirebaseService>();
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }
}
