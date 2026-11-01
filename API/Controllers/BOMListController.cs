using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Commands.CreateBOMList;
using BrilliantSystem.Application.Features.BOMLists.Commands.DeleteBOMList;
using BrilliantSystem.Application.Features.BOMLists.Commands.UpdateBOMList;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Application.Features.BOMLists.Queries.GetAllBOMLists;
using BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListById;
using BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListsCount;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class BOMListController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Bom.View)]
        [ProducesResponseType(typeof(ApiResponse<BOMListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BOMListDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetBOMListByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<BOMListDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Bom.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<BOMListDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<BOMListDto>>>> GetBOMLists(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllBOMListsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<BOMListDto>>.SuccessResult(result));
        }

        [HttpGet("count")]
        [Authorize(Policy = Permissions.Bom.View)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetBOMListsCount(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetBOMListsCountQuery(), cancellationToken);
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Bom.Create)]
        [ProducesResponseType(typeof(ApiResponse<BOMListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BOMListDto>>> Create(
            [FromBody] CreateBOMListCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BOMListDto>.SuccessResult(result, "BOMList created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Bom.Update)]
        [ProducesResponseType(typeof(ApiResponse<BOMListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BOMListDto>>> Update(
            Guid id,
            [FromBody] UpdateBOMListCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BOMListDto>.SuccessResult(result, "BOMList updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Bom.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteBOMListCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "BOMList deleted."));
        }
    }
}
