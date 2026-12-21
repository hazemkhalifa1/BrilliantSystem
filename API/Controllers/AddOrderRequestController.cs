using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.CancelAddOrder;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.RejectAddOrderRequest;
using BrilliantSystem.Application.Features.AddOrders.Dtos;
using BrilliantSystem.Application.Features.AddOrders.Queries.GetAddOrderById;
using BrilliantSystem.Application.Features.AddOrders.Queries.GetAddOrderByRequestId;
using BrilliantSystem.Application.Features.AddOrders.Queries.GetAllAddOrders;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Endpoints for Add Order Requests (workflow-driven).
    /// </summary>
    public class AddOrderRequestController : BaseAPIController
    {
        public class AddOrderAcceptPayload
        {
            public List<UpdateAddOrderItemDto>? Items { get; set; }
            public bool ConfirmPriceChanges { get; set; }
        }

        [HttpPost("create")]
        [Authorize(Policy = Permissions.AddOrders.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateAddOrderRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Add order request submitted."));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.AddOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AddOrderDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<AddOrderDto>>>> Get(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var query = new GetAllAddOrdersQuery
            {
                EmployeeId = CurrentEmployeeId,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await Mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<AddOrderDto>>.SuccessResult(result));
        }

        [HttpGet("{Id:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<AddOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AddOrderDto>>> GetById(
            Guid Id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAddOrderByIdQuery(Id), cancellationToken);
            return Ok(ApiResponse<AddOrderDto>.SuccessResult(result));
        }
        [HttpGet("request/{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<AddOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AddOrderDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAddOrderByRequestIdQuery(requestId), cancellationToken);
            return Ok(ApiResponse<AddOrderDto>.SuccessResult(result));
        }

        [HttpPost("{requestId:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid requestId,
            [FromQuery] string? comment,
            [FromBody] AddOrderAcceptPayload? payload,
            CancellationToken cancellationToken)
        {
            var command = new AcceptAddOrderRequestCommand
            {
                RequestId = requestId,
                UserId = CurrentUserId,
                RoleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty,
                Comment = comment,
                ConfirmPriceChanges = payload?.ConfirmPriceChanges == true,
                Items = payload?.Items?.ToList() ?? new List<UpdateAddOrderItemDto>()
            };

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Add order request accepted."));
        }

        [HttpPost("{requestId:guid}/items/update")]
        [Authorize(Policy = Permissions.AddOrders.Edit)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateItems(
            Guid requestId,
            [FromBody] Application.Features.AddOrderRequests.Commands.UpdateAddOrderItems.UpdateAddOrderItemsCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = requestId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Items updated."));
        }

        [HttpPost("{id:guid}/cancel")]
        [Authorize(Policy = Permissions.AddOrders.Cancel)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Cancel(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var command = new CancelAddOrderCommand
            {
                AddOrderId = id,
                UserId = CurrentUserId
            };

            var result = await Mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Add order cancelled."))
                : BadRequest(ApiResponse<bool>.FailureResult("The add order could not be cancelled."));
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
            var command = new RejectAddOrderRequestCommand
            {
                RequestId = requestId,
                UserId = CurrentUserId,
                RoleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty,
                Comment = comment
            };

            var result = await Mediator.Send(command, cancellationToken);
            return result
                ? Ok(ApiResponse<bool>.SuccessResult(result, "Add order request rejected."))
                : BadRequest(ApiResponse<bool>.FailureResult("The add order request could not be rejected."));
        }
    }
}