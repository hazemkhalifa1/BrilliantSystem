using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Domain.Entities;

/// <summary>
/// The application's identity user. Extends the ASP.NET Core Identity
/// user model so we can reuse UserManager/RoleManager for authentication
/// and authorization while adding our own profile properties.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    /// <summary>Convenience computed property.</summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>UTC timestamp of when the account was created.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Whether the account is active and allowed to sign in.</summary>
    public bool IsActive { get; set; } = true;

    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    /// <summary>
    /// Navigation collection to this user's persisted refresh tokens.
    /// Kept for rotation/revocation management.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    /// <summary>In-app notifications delivered to this user.</summary>
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    /// <summary>The user's notification channel preferences.</summary>
    public ICollection<NotificationSubscription> NotificationSubscriptions { get; set; } = new List<NotificationSubscription>();

    /// <summary>FCM device tokens registered by this user for push notifications.</summary>
    public ICollection<UserDeviceToken> DeviceTokens { get; set; } = new List<UserDeviceToken>();
}
