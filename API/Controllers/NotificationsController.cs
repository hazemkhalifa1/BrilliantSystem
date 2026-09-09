using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Notifications.Commands;
using BrilliantSystem.Application.Features.Notifications.Queries;
using BrilliantSystem.Application.Features.Notifications.Responses;
using BrilliantSystem.Application.Features.Subscriptions.Commands;
using BrilliantSystem.Application.Features.Subscriptions.Queries;
using BrilliantSystem.Application.Features.Subscriptions.Responses;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers;

public class NotificationsController : BaseAPIController
{

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<NotificationResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<NotificationResponse>>>> GetNotifications(
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUserNotificationsQuery { UserId = CurrentUserId, Limit = limit };
        var result = await Mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<NotificationResponse>>.SuccessResult(result));
    }

    [HttpPatch("{notificationId:guid}/read")]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> MarkAsRead(
        Guid notificationId,
        CancellationToken cancellationToken)
    {
        var command = new MarkNotificationAsReadCommand
        {
            NotificationId = notificationId,
            UserId = CurrentUserId,
        };

        await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Notification marked as read."));
    }

    [HttpPut("subscription")]
    [ProducesResponseType(typeof(ApiResponse<SubscriptionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SubscriptionResponse>>> UpdateSubscription(
        [FromBody] UpdateSubscriptionCommand command,
        CancellationToken cancellationToken)
    {
        command.UserId = CurrentUserId;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<SubscriptionResponse>.SuccessResult(result, "Subscription updated."));
    }

    [HttpGet("subscription")]
    [ProducesResponseType(typeof(ApiResponse<SubscriptionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SubscriptionResponse>>> GetSubscription(CancellationToken cancellationToken)
    {
        var query = new GetSubscriptionQuery { UserId = CurrentUserId };
        var result = await Mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<SubscriptionResponse>.SuccessResult(result));
    }

    [HttpPost("register-device-token")]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<Unit>>> RegisterDeviceToken(
        [FromBody] RegisterDeviceTokenCommand command,
        CancellationToken cancellationToken)
    {
        command.UserId = CurrentUserId;
        await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Device token registered."));
    }

    [HttpPost("send-to-role")]
    [Authorize(Policy = Permissions.Notifications.Create)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> SendToRole(
        [FromBody] SendNotificationToRoleCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Notification sent."));
    }
    private string CurrentUserId
        => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
}
