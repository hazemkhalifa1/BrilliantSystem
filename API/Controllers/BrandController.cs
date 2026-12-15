using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.Commands.CreateBrand;
using BrilliantSystem.Application.Features.Brands.Commands.DeleteBrand;
using BrilliantSystem.Application.Features.Brands.Commands.UpdateBrand;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Application.Features.Brands.Queries.GetAllBrands;
using BrilliantSystem.Application.Features.Brands.Queries.GetBrandById;
using BrilliantSystem.Application.Features.Brands.Queries.GetBrandNames;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class BrandController : BaseAPIController
    {
        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(
            [FromQuery] Guid? sectorId = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetBrandNamesQuery(sectorId), cancellationToken);
            return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Brands.View)]
        [ProducesResponseType(typeof(ApiResponse<BrandDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BrandDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetBrandByIdQuery { Id = id }, cancellationToken);
            return Ok(ApiResponse<BrandDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Brands.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<BrandDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<BrandDto>>>> GetBrands(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllBrandsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<BrandDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Brands.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateBrandCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Brand created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Brands.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateBrandCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Brand updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Brands.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteBrandCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Brand deleted."));
        }
    }
}
