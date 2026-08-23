using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Subscriptions.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Subscriptions.Queries;

/// <summary>
/// Reads the user's subscription. When no record exists yet the default
/// preferences (all channels on) are returned instead of an error, so the
/// client can always render the current state.
/// </summary>
public sealed class GetSubscriptionQueryHandler : IQueryHandler<GetSubscriptionQuery, SubscriptionResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSubscriptionQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<SubscriptionResponse> Handle(GetSubscriptionQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return SubscriptionResponse.Default(request.UserId);
        }

        var subscription = await _unitOfWork.Repository<NotificationSubscription>()
            .SingleOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        return subscription is null
            ? SubscriptionResponse.Default(request.UserId)
            : SubscriptionResponse.MapToResponse(subscription);
    }
}
