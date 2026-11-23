using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Commands.CreateExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Commands.DeleteExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Application.Features.ExitPermits.Queries.GetAllExitPermits;
using BrilliantSystem.Application.Features.ExitPermits.Queries.GetExitPermitById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ExitPermitController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.ExitPermits.View)]
        [ProducesResponseType(typeof(ApiResponse<ExitPermitDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ExitPermitDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetExitPermitByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ExitPermitDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.ExitPermits.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ExitPermitDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ExitPermitDto>>>> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] Guid? employeeId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllExitPermitsQuery
                {
                    Search = search,
                    From = from,
                    To = to,
                    EmployeeId = employeeId,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ExitPermitDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.ExitPermits.Create)]
        [ProducesResponseType(typeof(ApiResponse<ExitPermitDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ExitPermitDto>>> Create(
            [FromBody] CreateExitPermitCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ExitPermitDto>.SuccessResult(result, "ExitPermit created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.ExitPermits.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateExitPermitCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "ExitPermit updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.ExitPermits.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteExitPermitCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "ExitPermit deleted."));
        }
    }
}
