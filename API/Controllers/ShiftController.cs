using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Shifts.Commands.CreateShift;
using BrilliantSystem.Application.Features.Shifts.Commands.DeleteShift;
using BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Application.Features.Shifts.Queries.GetAllShift;
using BrilliantSystem.Application.Features.Shifts.Queries.GetShiftsById;
using BrilliantSystem.Application.Features.Shifts.Queries.GetShitsNames;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ShiftController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Shifts.View)]
        [ProducesResponseType(typeof(ApiResponse<ShiftDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetShiftsByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ShiftDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Shifts.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ShiftDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ShiftDto>>>> GetShifts(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllShiftsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ShiftDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Shifts.Create)]
        [ProducesResponseType(typeof(ApiResponse<ShiftDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> Create(
            [FromBody] CreateShiftCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ShiftDto>.SuccessResult(result, "Shift created."));
        }

        [HttpGet("names")]
        [Authorize(Policy = Permissions.Shifts.View)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ItemNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ItemNameDto>>>> GetShiftNames(
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetShitsNamesQuery(), cancellationToken);
            return Ok(ApiResponse<IEnumerable<ItemNameDto>>.SuccessResult(result));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Shifts.Update)]
        [ProducesResponseType(typeof(ApiResponse<ShiftDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> Update(
            Guid id,
            [FromBody] UpdateShiftCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ShiftDto>.SuccessResult(result, "Shift updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Shifts.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteShiftCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Shift deleted."));
        }
    }
}
