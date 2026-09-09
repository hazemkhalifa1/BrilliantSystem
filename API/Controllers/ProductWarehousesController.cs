using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Commands.CreateProductWarehouse;
using BrilliantSystem.Application.Features.ProductWarehouses.Commands.DeleteProductWarehouse;
using BrilliantSystem.Application.Features.ProductWarehouses.Commands.UpdateProductWarehouse;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;
using BrilliantSystem.Application.Features.ProductWarehouses.Queries.GetProductWarehouses;
using BrilliantSystem.Application.Features.ProductWarehouses.Queries.GatProductWarehousesById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ProductWarehousesController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Stock.View)]
        [ProducesResponseType(typeof(ApiResponse<ProductWarehouseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductWarehouseDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetProductWarehouseByIdQurey { Id = id }, cancellationToken);
            return Ok(ApiResponse<ProductWarehouseDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Stock.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductWarehouseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ProductWarehouseDto>>>> GetProductWarehouses(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetProductWarehousesQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ProductWarehouseDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Stock.Create)]
        [ProducesResponseType(typeof(ApiResponse<ProductWarehouseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ProductWarehouseDto>>> Create(
            [FromBody] CreateProductWarehouseCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ProductWarehouseDto>.SuccessResult(result, "ProductWarehouse created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Stock.Update)]
        [ProducesResponseType(typeof(ApiResponse<ProductWarehouseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ProductWarehouseDto>>> Update(
            Guid id,
            [FromBody] UpdateProductWarehouseCommand command,
            CancellationToken cancellationToken)
        {
            var updateCommand = command with { Id = id };
            var result = await Mediator.Send(updateCommand, cancellationToken);
            return Ok(ApiResponse<ProductWarehouseDto>.SuccessResult(result, "ProductWarehouse updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Stock.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteProductWarehouseCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(true, "ProductWarehouse deleted."));
        }
    }
}
