using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Notifications.Responses;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Notifications.Queries;

/// <summary>
/// Reads the authenticated user's in-app notifications from the DB through
/// the Unit of Work, newest first, mapped to <see cref="NotificationResponse"/>.
/// </summary>
public sealed class GetUserNotificationsQueryHandler : IQueryHandler<GetUserNotificationsQuery, IReadOnlyList<NotificationResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUserNotificationsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<NotificationResponse>> Handle(
        GetUserNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return Array.Empty<NotificationResponse>();
        }

        var notifications = await _unitOfWork.Repository<Notification>()
            .Query(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(request.Limit)
            .ToListAsync(cancellationToken);

        return notifications.Select(NotificationResponse.MapToResponse).ToList();
    }
}
