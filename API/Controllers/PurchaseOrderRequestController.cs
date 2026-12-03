using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.AcceptPurchaseOrderRequest;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CancelPurchaseOrderRequest;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.RejectPurchaseOrderRequest;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Dtos;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Queries;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Self-service endpoints that let an employee submit a purchase order
    /// request. The employee id always comes from the JWT claims, never from the
    /// request body.
    /// </summary>
    public class PurchaseOrderRequestController : BaseAPIController
    {
        [HttpPost("create")]
        [Authorize(Policy = Permissions.PurchaseOrders.Create)]
        [RequestSizeLimit(52_428_800)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromForm] CreatePurchaseOrderRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Purchase order request submitted."));
        }

        [HttpGet("{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<PurchaseOrderRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PurchaseOrderRequestDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetPurchaseOrderRequestQuery { RequestId = requestId, UserId = CurrentUserId }, cancellationToken);
            return Ok(ApiResponse<PurchaseOrderRequestDto>.SuccessResult(result));
        }

        /// <summary>
        /// Approves the request and moves the linked purchase order to InProgress
        /// so it appears in the purchasing index and can be finished.
        /// </summary>
        [HttpPost("{requestId:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid requestId,
            [FromQuery] string? comment,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));

            var roleName = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).FirstOrDefault();
            var result = await Mediator.Send(new AcceptPurchaseOrderRequestCommand
            {
                RequestId = requestId,
                UserId = approverId,
                RoleName = roleName!,
                Comment = comment
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Purchase order request accepted."))
                : BadRequest(ApiResponse<bool>.FailureResult("The purchase order request could not be accepted. Check the order status and the approver's workflow step."));
        }

        [HttpPost("{requestId:guid}/reject")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Reject(
            [FromRoute] Guid requestId,
            [FromQuery] string? comment,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));

            var roleName = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).FirstOrDefault();
            var result = await Mediator.Send(new RejectPurchaseOrderRequestCommand
            {
                RequestId = requestId,
                UserId = approverId,
                RoleName = roleName!,
                Comment = comment
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Purchase order request rejected."))
                : BadRequest(ApiResponse<bool>.FailureResult("The purchase order request could not be rejected."));
        }

        /// <summary>
        /// Cancels the workflow step owned by the requesting employee and marks
        /// the linked purchase order as cancelled. Takes the purchase order id
        /// because that is what the self-service list exposes.
        /// </summary>
        [HttpPost("cancel/{purchaseOrderId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Cancel(
            [FromRoute] Guid purchaseOrderId,
            CancellationToken cancellationToken)
        {
            var userId = CurrentUserId;
            if (userId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve user identity."));

            var result = await Mediator.Send(new CancelPurchaseOrderRequestCommand
            {
                PurchaseOrderId = purchaseOrderId,
                UserId = userId
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Purchase order request cancelled."))
                : BadRequest(ApiResponse<bool>.FailureResult("The purchase order request could not be cancelled."));
        }
    }
}