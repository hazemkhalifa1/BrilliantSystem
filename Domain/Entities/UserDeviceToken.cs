namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// An FCM registration token for a user's device. A user may own several
/// tokens (one per device); the push channel resolves all tokens for a
/// user and targets every one of them.
/// </summary>
public class UserDeviceToken : BaseEntity
{
    /// <summary>FK to the owning user (<see cref="ApplicationUser.Id"/>).</summary>
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    /// <summary>The Firebase Cloud Messaging registration token.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Optional friendly name for the device, e.g. "iPhone 15".</summary>
    public string? DeviceName { get; set; }
}
