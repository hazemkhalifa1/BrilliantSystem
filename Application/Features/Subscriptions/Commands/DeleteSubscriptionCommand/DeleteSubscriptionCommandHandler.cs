using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Subscriptions.Commands;

public sealed class DeleteSubscriptionCommandHandler : ICommandHandler<DeleteSubscriptionCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public DeleteSubscriptionCommandHandler(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<bool> Handle(DeleteSubscriptionCommand request, CancellationToken cancellationToken)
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
            throw new NotFoundException(nameof(NotificationSubscription), request.UserId);
        }

        _unitOfWork.Repository<NotificationSubscription>().Delete(subscription);
        var result = await _unitOfWork.CompleteAsync(cancellationToken);

        if (result <= 0)
        {
            throw new Exception("Failed to delete subscription.");
        }

        return true;
    }
}
