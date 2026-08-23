namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// Per-user delivery preferences for notification channels.
/// In-app is deliberately <em>not</em> represented here — it is always on.
/// </summary>
public class NotificationSubscription : BaseEntity
{
    /// <summary>FK to the owning user (<see cref="ApplicationUser.Id"/>).</summary>
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    /// <summary>When true the user receives e-mail notifications.</summary>
    public bool IsEmailEnabled { get; set; } = true;

    /// <summary>When true the user receives push notifications via FCM.</summary>
    public bool IsPushEnabled { get; set; } = true;
}
