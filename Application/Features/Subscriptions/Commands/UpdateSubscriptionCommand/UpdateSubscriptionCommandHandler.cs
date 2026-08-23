using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Subscriptions.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

/// <summary>
/// Upserts the user's notification subscription: creates it on first
/// update, otherwise toggles the requested flags. In-app is always on.
/// </summary>
public sealed class UpdateSubscriptionCommandHandler : ICommandHandler<UpdateSubscriptionCommand, SubscriptionResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateSubscriptionCommandHandler(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<SubscriptionResponse> Handle(UpdateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            throw new UnauthorizedException("The authenticated user could not be resolved.");
        }

        if (await _userManager.FindByIdAsync(request.UserId) is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.UserId);
        }

        var subscription = await _unitOfWork.Repository<NotificationSubscription>()
            .SingleOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        if (subscription is null)
        {
            subscription = new NotificationSubscription
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                IsEmailEnabled = request.IsEmailEnabled,
                IsPushEnabled = request.IsPushEnabled,
            };

            await _unitOfWork.Repository<NotificationSubscription>().AddAsync(subscription, cancellationToken);
        }
        else
        {
            subscription.IsEmailEnabled = request.IsEmailEnabled;
            subscription.IsPushEnabled = request.IsPushEnabled;
            _unitOfWork.Repository<NotificationSubscription>().Update(subscription);
        }

        await _unitOfWork.CompleteAsync(cancellationToken);

        return SubscriptionResponse.MapToResponse(subscription);
    }
}
