using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrders.Commands.FinishManufacturingOrder;
using BrilliantSystem.Application.Features.ManufacturingOrders.Commands.UpdateManufacturingOrder;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetAllManufacturingOrders;
using BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetManufacturingOrderById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ManufacturingOrderController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.ManufacturingOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<ManufacturingOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ManufacturingOrderDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetManufacturingOrderByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ManufacturingOrderDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.ManufacturingOrders.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ManufacturingOrderDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ManufacturingOrderDto>>>> GetManufacturingOrders(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllManufacturingOrdersQuery { Search = search, Page = page, PageSize = pageSize, EmployeeId = CurrentEmployeeId },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ManufacturingOrderDto>>.SuccessResult(result));
        }

        [HttpPost("finish")]
        [Authorize(Policy = Permissions.ManufacturingOrders.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Finish(
            [FromBody] FinishManufacturingOrderCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Manufacturing order finished."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.ManufacturingOrders.Update)]
        [ProducesResponseType(typeof(ApiResponse<ManufacturingOrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ManufacturingOrderDto>>> Update(
            Guid id,
            [FromBody] UpdateManufacturingOrderCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ManufacturingOrderDto>.SuccessResult(result, "ManufacturingOrder updated."));
        }
    }
}