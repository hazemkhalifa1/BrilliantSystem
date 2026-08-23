using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Registers (or updates) an FCM device token for the authenticated user so
/// push notifications can be delivered to their device.
/// </summary>
public sealed class RegisterDeviceTokenCommand : ICommand<Unit>
{
    /// <summary>Populated by the controller from the authenticated user's claims.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>The Firebase Cloud Messaging registration token.</summary>
    public string DeviceToken { get; set; } = string.Empty;

    /// <summary>Optional friendly device name, e.g. "iPhone 15".</summary>
    public string? DeviceName { get; set; }
}
