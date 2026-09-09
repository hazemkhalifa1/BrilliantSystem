using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer;
using BrilliantSystem.Application.Features.SheetOffers.Commands.DeleteSheetOffer;
using BrilliantSystem.Application.Features.SheetOffers.Commands.UpdateSheetOffer;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Application.Features.SheetOffers.Queries.GetAllSheetOffers;
using BrilliantSystem.Application.Features.SheetOffers.Queries.GetSheetOfferById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class SheetOffersController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.SheetOffers.View)]
        [ProducesResponseType(typeof(ApiResponse<SheetOfferDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<SheetOfferDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSheetOfferByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<SheetOfferDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.SheetOffers.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SheetOfferDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<SheetOfferDto>>>> GetSheetOffers(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllSheetOffersQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<SheetOfferDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.SheetOffers.Create)]
        [ProducesResponseType(typeof(ApiResponse<SheetOfferDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<SheetOfferDto>>> Create(
            [FromBody] CreateSheetOfferCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<SheetOfferDto>.SuccessResult(result, "SheetOffer created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.SheetOffers.Update)]
        [ProducesResponseType(typeof(ApiResponse<SheetOfferDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<SheetOfferDto>>> Update(
            Guid id,
            [FromBody] UpdateSheetOfferCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<SheetOfferDto>.SuccessResult(result, "SheetOffer updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.SheetOffers.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteSheetOfferCommand(id), cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(true, "SheetOffer deleted."));
        }
    }
}
