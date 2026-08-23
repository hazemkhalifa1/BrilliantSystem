namespace BrilliantSystem.Application.Interfaces.Notifications;

/// <summary>
/// Facade used by Application handlers to dispatch notifications. The
/// implementation resolves each user's subscription preferences and picks
/// the eligible channel strategies (Strategy Pattern). Per the design
/// decision, MediatR events are NOT used for notifications — services only.
/// </summary>
public interface INotificationService
{
    /// <summary>Sends a notification to a single user through their eligible channels.</summary>
    Task SendToUserAsync(string userId, string title, string message, CancellationToken ct = default);

    /// <summary>Sends a notification to every user that belongs to the given role.</summary>
    Task SendToRoleAsync(string role, string title, string message, CancellationToken ct = default);
}
