using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.AcceptReleaseOrderRequest;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CancelReleaseOrder;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CreateReleaseOrderRequest;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.RejectReleaseOrderRequest;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.UpdateReleaseOrderItems;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetAllReleaseOrders;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderById;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderByRequestId;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Endpoints for Release Order Requests (workflow-driven).
    /// </summary>
    public class ReleaseOrderController : BaseAPIController
    {
        public class ReleaseOrderAcceptPayload
        {
            public List<Application.Features.ReleaseOrderRequests.Commands.AcceptReleaseOrderRequest.UpdateReleaseOrderItemDto>? Items { get; set; }
            public bool ConfirmPriceChanges { get; set; }
        }

        [HttpPost("create")]
        [Authorize(Policy = Permissions.ReleaseOrders.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateReleaseOrderRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Release order request submitted."));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.ReleaseOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ReleaseOrderDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ReleaseOrderDto>>>> Get(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var query = new GetAllReleaseOrdersQuery
            {
                EmployeeId = CurrentEmployeeId,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await Mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<ReleaseOrderDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.ReleaseOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<ReleaseOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ReleaseOrderDto>>> GetByReleaseOrderId(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetReleaseOrderByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ReleaseOrderDto>.SuccessResult(result));
        }

        [HttpGet("request/{id:guid}")]
        [Authorize(Policy = Permissions.ReleaseOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<ReleaseOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ReleaseOrderDto>>> GetByRequestId(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetReleaseOrderByRequestIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ReleaseOrderDto>.SuccessResult(result));
        }

        [HttpPost("{requestId:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid requestId,
            [FromQuery] string? comment,
            [FromBody] ReleaseOrderAcceptPayload? payload,
            CancellationToken cancellationToken)
        {
            var command = new AcceptReleaseOrderRequestCommand
            {
                RequestId = requestId,
                UserId = CurrentUserId,
                RoleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty,
                Comment = comment,
                ConfirmPriceChanges = payload?.ConfirmPriceChanges == true,
                Items = payload?.Items?.ToList()
                        ?? new List<Application.Features.ReleaseOrderRequests.Commands.AcceptReleaseOrderRequest.UpdateReleaseOrderItemDto>()
            };

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Release order request accepted."));
        }

        [HttpPost("{id:guid}/items/update")]
        [Authorize(Policy = Permissions.ReleaseOrders.Edit)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateItems(
            Guid id,
            [FromBody] UpdateReleaseOrderItemsCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Items updated."));
        }

        [HttpPost("{id:guid}/cancel")]
        [Authorize(Policy = Permissions.ReleaseOrders.Cancel)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Cancel(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var command = new CancelReleaseOrderCommand
            {
                ReleaseOrderId = id,
                UserId = CurrentUserId
            };

            var result = await Mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Release order cancelled."))
                : BadRequest(ApiResponse<bool>.FailureResult("The release order could not be cancelled."));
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
            var command = new RejectReleaseOrderRequestCommand
            {
                RequestId = requestId,
                UserId = CurrentUserId,
                RoleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty,
                Comment = comment
            };

            var result = await Mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Release order request rejected."))
                : BadRequest(ApiResponse<bool>.FailureResult("The release order request could not be rejected."));
        }
    }
}