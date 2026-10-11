using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.PurchaseOrders.Commands.FinishPurchaseOrder;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;
using BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetAllPurchaseOrders;
using BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetPurchaseOrderById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class PurchaseOrderController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.PurchaseOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<PurchaseOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetPurchaseOrderByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<PurchaseOrderDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.PurchaseOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<PurchaseOrderDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<PurchaseOrderDto>>>> GetPurchaseOrders(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllPurchaseOrdersQuery { Search = search, Page = page, PageSize = pageSize, EmployeeId = CurrentEmployeeId },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<PurchaseOrderDto>>.SuccessResult(result));
        }

        [HttpPost("finish")]
        [Authorize(Policy = Permissions.PurchaseOrders.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Finish(
            [FromBody] FinishPurchaseOrderCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Purchase order finished and an Add Order was created for review."));
        }
    }
}