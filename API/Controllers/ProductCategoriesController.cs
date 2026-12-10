using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.ProductCategories.Commands.CreateProductCategory;
using BrilliantSystem.Application.Features.ProductCategories.Commands.DeleteProductCategory;
using BrilliantSystem.Application.Features.ProductCategories.Commands.UpdateProductCategory;
using BrilliantSystem.Application.Features.ProductCategories.DTOs;
using BrilliantSystem.Application.Features.ProductCategories.Queries.GetAllProductCategories;
using BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoriesNames;
using BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoryById;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ProductCategoriesController : BaseAPIController
    {
        /// <summary>
        /// Lightweight Id + Name category list (GET api/ProductCategories/names)
        /// for dropdowns; pass brandId to narrow it to one brand's categories.
        /// </summary>
        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(
            [FromQuery] Guid? brandId = null,
            [FromQuery] Guid? sectorId = null,
            CancellationToken cancellationToken = default)
        {
            if (brandId.HasValue && brandId.Value == Guid.Empty)
            {
                return BadRequest(ApiResponse<List<ItemNameDto>>.FailureResult("Invalid brand id."));
            }

            var result = await Mediator.Send(new GetProductCategoriesNamesQuery(brandId, sectorId), cancellationToken);
            return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductCategoryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ProductCategoryDto>>>> GetCategories(
            [FromQuery] Guid? brandId = null,
            [FromQuery] Guid? sectorId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllProductCategoriesQuery { BrandId = brandId, SectorId = sectorId, Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ProductCategoryDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<ProductCategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductCategoryDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetProductCategoryByIdQuery { Id = id }, cancellationToken);
            return Ok(ApiResponse<ProductCategoryDto>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Products.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateProductCategoryCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Products.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateProductCategoryCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Products.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteProductCategoryCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Category deleted."));
        }
    }
}
