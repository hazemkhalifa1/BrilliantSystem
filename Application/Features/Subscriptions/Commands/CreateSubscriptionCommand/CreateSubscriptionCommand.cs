using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Subscriptions.Responses;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class CreateSubscriptionCommand : ICommand<SubscriptionResponse>
{
    public string UserId { get; set; } = string.Empty;
    public bool IsEmailEnabled { get; set; } = true;
    public bool IsPushEnabled { get; set; } = true;
}
