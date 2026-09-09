using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.CreateAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance;
using BrilliantSystem.Application.Features.Advances.Dtos;
using BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById;
using BrilliantSystem.Application.Features.Advances.Query.GetAllAdvancies;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class AdvancesController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.View)]
        [ProducesResponseType(typeof(ApiResponse<AdvanceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdvanceByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<AdvanceDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Advances.View)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AdvanceDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<AdvanceDto>>>> GetAdvances(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllAdvanciesQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<IReadOnlyList<AdvanceDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Advances.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> Create(
            [FromBody] CreateAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> Update(
            Guid id,
            [FromBody] UpdateAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance updated."));
        }

        [HttpPost("{id:guid}/complete")]
        [Authorize(Policy = Permissions.Advances.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Complete(
            Guid id,
            [FromBody] CompleteAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance completed."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteAdvanceCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Advance deleted."));
        }
    }
}
