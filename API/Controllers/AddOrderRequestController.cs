using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest;
using BrilliantSystem.Application.Features.AddOrderRequests.Dtos;
using BrilliantSystem.Application.Features.AddOrderRequests.Queries.GetAddOrderRequest;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Endpoints for Add Order Requests (workflow-driven).
    /// </summary>
    public class AddOrderRequestController : BaseAPIController
    {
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

        [HttpGet("{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<AddOrderRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AddOrderRequestDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAddOrderRequestQuery { RequestId = requestId, UserId = CurrentUserId }, cancellationToken);
            return Ok(ApiResponse<AddOrderRequestDto>.SuccessResult(result));
        }

        [HttpPost("{requestId:guid}/items/update")]
        [Authorize(Policy = Permissions.AddOrders.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateItems(
            Guid requestId,
            [FromBody] Application.Features.AddOrderRequests.Commands.UpdateAddOrderItems.UpdateAddOrderItemsCommand command,
            CancellationToken cancellationToken)
        {
            command.RequestId = requestId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Items updated."));
        }
    }
}