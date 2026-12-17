using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.HiringDocTypes.Commands.CreateHiringDocType;
using BrilliantSystem.Application.Features.HiringDocTypes.Commands.DeleteHiringDocType;
using BrilliantSystem.Application.Features.HiringDocTypes.Commands.UpdateHiringDocType;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetAllHiringDocTypes;
using BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypeById;
using BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypesNames;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class HiringDocTypesController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<HiringDocTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<HiringDocTypeDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.DocTypes.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectDocTypes.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetHiringDocTypeByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<HiringDocTypeDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<HiringDocTypeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<HiringDocTypeDto>>>> GetHiringDocTypes(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.DocTypes.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectDocTypes.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(
                new GetAllHiringDocTypesQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<HiringDocTypeDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.DocTypes.Create)]
        [ProducesResponseType(typeof(ApiResponse<HiringDocTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<HiringDocTypeDto>>> Create(
            [FromBody] CreateHiringDocTypeCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<HiringDocTypeDto>.SuccessResult(result, "HiringDocType created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Update)]
        [ProducesResponseType(typeof(ApiResponse<HiringDocTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<HiringDocTypeDto>>> Update(
            Guid id,
            [FromBody] UpdateHiringDocTypeCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<HiringDocTypeDto>.SuccessResult(result, "HiringDocType updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteHiringDocTypeCommand(id), cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(true, "HiringDocType deleted."));
        }

        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ItemNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ItemNameDto>>>> GetHiringDocTypesNames(
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetHiringDocTypesNamesQuery(), cancellationToken);
            return Ok(ApiResponse<IEnumerable<ItemNameDto>>.SuccessResult(result));
        }

    }
}
