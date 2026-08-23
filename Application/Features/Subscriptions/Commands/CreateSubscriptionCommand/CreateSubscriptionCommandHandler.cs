using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Subscriptions.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class CreateSubscriptionCommandHandler : ICommandHandler<CreateSubscriptionCommand, SubscriptionResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public CreateSubscriptionCommandHandler(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<SubscriptionResponse> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            throw new UnauthorizedException("The authenticated user could not be resolved.");
        }

        if (await _userManager.FindByIdAsync(request.UserId) is null)
        {
            throw new NotFoundException(nameof(ApplicationUser), request.UserId);
        }

        var existing = await _unitOfWork.Repository<NotificationSubscription>()
            .SingleOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        if (existing is not null)
        {
            throw new Exception("A subscription already exists for this user. Use Update instead.");
        }

        var subscription = new NotificationSubscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            IsEmailEnabled = request.IsEmailEnabled,
            IsPushEnabled = request.IsPushEnabled,
        };

        await _unitOfWork.Repository<NotificationSubscription>().AddAsync(subscription, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return SubscriptionResponse.MapToResponse(subscription);
    }
}
