using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Subscriptions.Responses;

/// <summary>
/// Response describing a user's notification channel preferences.
/// Manual mapping (no AutoMapper) lives in <see cref="MapToResponse"/>.
/// </summary>
public class SubscriptionResponse
{
    public string UserId { get; set; } = string.Empty;

    public bool IsEmailEnabled { get; set; }

    public bool IsPushEnabled { get; set; }

    /// <summary>In-app is always on and therefore not user-configurable.</summary>
    public bool IsInAppEnabled { get; set; } = true;

    public static SubscriptionResponse MapToResponse(NotificationSubscription subscription) => new()
    {
        UserId = subscription.UserId.ToString(),
        IsEmailEnabled = subscription.IsEmailEnabled,
        IsPushEnabled = subscription.IsPushEnabled,
    };

    /// <summary>
    /// Used when no subscription record exists yet: returns the default
    /// preferences (all channels on).
    /// </summary>
    public static SubscriptionResponse Default(string userId) => new()
    {
        UserId = userId,
        IsEmailEnabled = true,
        IsPushEnabled = true,
    };
}
