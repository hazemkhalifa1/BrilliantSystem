using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Products.Commands;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Application.Features.Products.Queries;
using BrilliantSystem.Application.Features.Products.Queries.GetProductCardById;
using BrilliantSystem.Application.Features.Products.Queries.GetProductNames;
using BrilliantSystem.Application.Features.Products.Queries.GetProductsCount;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class ProductsController : BaseAPIController
{
    private bool CanViewPrice => User.HasClaim(Permissions.ClaimType, Permissions.Products.ViewPrice);

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<ProductCardDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductCardDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductCardByIdQuery { Id = id, CanViewPrice = CanViewPrice }, cancellationToken);
        return Ok(ApiResponse<ProductCardDto>.SuccessResult(result));
    }

    [HttpGet("card/{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProductCardById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductCardByIdQuery { Id = id, CanViewPrice = CanViewPrice }, cancellationToken);
        return Ok(ApiResponse<ProductCardDto>.SuccessResult(result));
    }

        [HttpGet("count")]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetProductsCountQuery(), cancellationToken);
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Products.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetProductsQuery { Search = search, Page = page, PageSize = pageSize, CanViewPrice = CanViewPrice },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult(result));
        }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        if (!CanViewPrice) result.Price = 0;
        return Ok(ApiResponse<ProductDto>.SuccessResult(result, "Product created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Update)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(
        Guid id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        command.PreservePrice = !CanViewPrice;
        var result = await Mediator.Send(command, cancellationToken);
        if (!CanViewPrice) result.Price = 0;
        return Ok(ApiResponse<ProductDto>.SuccessResult(result, "Product updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteProductCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Product deleted."));
    }
}
