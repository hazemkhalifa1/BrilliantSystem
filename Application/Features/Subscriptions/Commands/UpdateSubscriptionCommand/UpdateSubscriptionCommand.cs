using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Subscriptions.Responses;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

/// <summary>
/// Updates a user's notification channel preferences. In-app cannot be
/// disabled and is intentionally not part of this command.
/// </summary>
public sealed class UpdateSubscriptionCommand : ICommand<SubscriptionResponse>
{
    /// <summary>Populated by the controller from the authenticated user's claims.</summary>
    public string UserId { get; set; } = string.Empty;

    public bool IsEmailEnabled { get; set; } = true;

    public bool IsPushEnabled { get; set; } = true;
}
