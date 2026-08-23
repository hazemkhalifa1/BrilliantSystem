using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Subscriptions.Responses;

namespace BrilliantSystem.Application.Features.Subscriptions.Queries;

/// <summary>
/// Returns the current notification channel preferences for the
/// authenticated user.
/// </summary>
public sealed class GetSubscriptionQuery : IQuery<SubscriptionResponse>
{
    /// <summary>Populated by the controller from the authenticated user's claims.</summary>
    public string UserId { get; set; } = string.Empty;
}
