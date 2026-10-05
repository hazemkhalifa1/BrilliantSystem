using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.AcceptManufacturingOrderRequest;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CancelManufacturingOrderRequest;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CreateManufacturingOrderRequest;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.RejectManufacturingOrderRequest;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Dtos;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Queries;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Self-service endpoints that let an employee submit a manufacturing order
    /// request. The employee id always comes from the JWT claims, never from the
    /// request body.
    /// </summary>
    public class ManufacturingOrderRequestController : BaseAPIController
    {
        [HttpPost("create")]
        [Authorize(Policy = Permissions.ManufacturingOrders.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateManufacturingOrderRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Manufacturing order request submitted."));
        }

        [HttpGet("{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<ManufacturingOrderRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ManufacturingOrderRequestDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetManufacturingOrderRequestQuery { RequestId = requestId, UserId = CurrentUserId }, cancellationToken);
            return Ok(ApiResponse<ManufacturingOrderRequestDto>.SuccessResult(result));
        }

        /// <summary>
        /// Approves the request and moves the linked order to InProduction,
        /// consuming the component stock declared in its BOM.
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
            var result = await Mediator.Send(new AcceptManufacturingOrderRequestCommand
            {
                RequestId = requestId,
                UserId = approverId,
                RoleName = roleName!,
                Comment = comment
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Manufacturing order request accepted."))
                : BadRequest(ApiResponse<bool>.FailureResult("The manufacturing order request could not be accepted. Check the order status, the approver's workflow step, and BOM component stock."));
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
            var result = await Mediator.Send(new RejectManufacturingOrderRequestCommand
            {
                RequestId = requestId,
                UserId = approverId,
                RoleName = roleName!,
                Comment = comment
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Manufacturing order request rejected."))
                : BadRequest(ApiResponse<bool>.FailureResult("The manufacturing order request could not be rejected."));
        }

        /// <summary>
        /// Cancels the workflow step owned by the requesting employee and marks
        /// the linked order as cancelled. Takes the manufacturing order id because
        /// that is what the self-service list exposes.
        /// </summary>
        [HttpPost("cancel/{manufacturingOrderId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Cancel(
            [FromRoute] Guid manufacturingOrderId,
            CancellationToken cancellationToken)
        {
            var userId = CurrentUserId;
            if (userId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve user identity."));

            var result = await Mediator.Send(new CancelManufacturingOrderRequestCommand
            {
                ManufactoringOrderId = manufacturingOrderId,
                UserId = userId
            }, cancellationToken);

            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Manufacturing order request cancelled."))
                : BadRequest(ApiResponse<bool>.FailureResult("The manufacturing order request could not be cancelled."));
        }
    }
}