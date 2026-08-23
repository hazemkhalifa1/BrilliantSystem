using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using MediatR;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Marks a notification as read. The user id is validated against the
/// notification's owner so cross-user mutation is impossible.
/// </summary>
public sealed class MarkNotificationAsReadCommandHandler : ICommandHandler<MarkNotificationAsReadCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkNotificationAsReadCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            throw new UnauthorizedException("The authenticated user could not be resolved.");
        }

        var notification = await _unitOfWork.Repository<Notification>()
            .SingleOrDefaultAsync(n => n.Id == request.NotificationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Notification), request.NotificationId);

        if (notification.UserId != userId)
        {
            throw new NotFoundException(nameof(Notification), request.NotificationId);
        }

        notification.IsRead = true;
        _unitOfWork.Repository<Notification>().Update(notification);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return Unit.Value;
    }
}
