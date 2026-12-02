using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Suppliers.Commands.CreateSupplier;
using BrilliantSystem.Application.Features.Suppliers.Commands.DeleteSupplier;
using BrilliantSystem.Application.Features.Suppliers.Commands.UpdateSupplier;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Application.Features.Suppliers.Queries.GetAllSuppliers;
using BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierById;
using BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierNames;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class SuppliersController : BaseAPIController
    {
        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(int supplierType, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupplierNamesQuery((PurchaseOrderType)supplierType), cancellationToken);
            return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Suppliers.View)]
        [ProducesResponseType(typeof(ApiResponse<SupplierDetalisDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<SupplierDetalisDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSupplierByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<SupplierDetalisDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Suppliers.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SupplierDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<SupplierDto>>>> GetSuppliers(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllSuppliersQuery { Search = search ?? string.Empty, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<SupplierDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Suppliers.Create)]
        [ProducesResponseType(typeof(ApiResponse<SupplierDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<SupplierDto>>> Create(
            [FromBody] CreateSupplierCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<SupplierDto>.SuccessResult(result, "Supplier created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Suppliers.Update)]
        [ProducesResponseType(typeof(ApiResponse<SupplierDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<SupplierDto>>> Update(
            Guid id,
            [FromBody] UpdateSupplierCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<SupplierDto>.SuccessResult(result, "Supplier updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Suppliers.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteSupplierCommand(id), cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(true, "Supplier deleted."));
        }
    }
}
