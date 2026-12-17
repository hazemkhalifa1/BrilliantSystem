using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Commands.CreateHiringDoc;
using BrilliantSystem.Application.Features.HiringDocs.Commands.DeleteHiringDoc;
using BrilliantSystem.Application.Features.HiringDocs.Commands.UpdateHiringDoc;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Application.Features.HiringDocs.Queries.GetAllHiringDocs;
using BrilliantSystem.Application.Features.HiringDocs.Queries.GetHiringDocById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class HiringDocController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<HiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<HiringDocDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.DocTypes.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectDocTypes.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetHiringDocByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<HiringDocDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<HiringDocDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<HiringDocDto>>>> GetHiringDocs(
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
                new GetAllHiringDocsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<HiringDocDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.DocTypes.Create)]
        [ProducesResponseType(typeof(ApiResponse<HiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<HiringDocDto>>> Create(
            [FromBody] CreateHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<HiringDocDto>.SuccessResult(result, "HiringDoc created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Update)]
        [ProducesResponseType(typeof(ApiResponse<HiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<HiringDocDto>>> Update(
            Guid id,
            [FromBody] UpdateHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<HiringDocDto>.SuccessResult(result, "HiringDoc updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteHiringDocCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "HiringDoc deleted."));
        }
    }
}
