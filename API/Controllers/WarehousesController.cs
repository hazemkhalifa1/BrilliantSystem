using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Warehouses.Commands;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Application.Features.Warehouses.Queries;
using BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehouseNames;
using BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehousesCount;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class WarehousesController : BaseAPIController
{

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetWarehouseNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetWarehouseByIdQuery { Id = id };
        var result = await Mediator.Send(request, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result));
    }

    [HttpGet("count")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetWarehousesCountQuery(), cancellationToken);
        return Ok(ApiResponse<int>.SuccessResult(result));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<WarehouseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseDto>>>> GetWarehouses(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetWarehousesQuery { Search = search, Page = page, PageSize = pageSize },
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<WarehouseDto>>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Warehouses.Create)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Create(
        [FromBody] CreateWarehouseCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result, "Warehouse created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.Update)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Update(
        Guid id,
        [FromBody] UpdateWarehouseCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result, "Warehouse updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteWarehouseCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Warehouse deleted."));
    }
}
