using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces.Notifications;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Validates that the target role exists, then delegates the actual fan-out
/// to <see cref="INotificationService"/> which resolves per-user channels.
/// </summary>
public sealed class SendNotificationToRoleCommandHandler : ICommandHandler<SendNotificationToRoleCommand, Unit>
{
    private readonly INotificationService _notificationService;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public SendNotificationToRoleCommandHandler(
        INotificationService notificationService,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _notificationService = notificationService;
        _roleManager = roleManager;
    }

    public async Task<Unit> Handle(SendNotificationToRoleCommand request, CancellationToken cancellationToken)
    {
        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            throw new NotFoundException($"Role '{request.Role}' was not found.");
        }

        await _notificationService.SendToRoleAsync(request.Role, request.Title, request.Message, cancellationToken);
        return Unit.Value;
    }
}
