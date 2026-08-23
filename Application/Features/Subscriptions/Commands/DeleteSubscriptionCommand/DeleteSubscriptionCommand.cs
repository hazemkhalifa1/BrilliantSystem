using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class DeleteSubscriptionCommand : ICommand<bool>
{
    public string UserId { get; set; } = string.Empty;
}
