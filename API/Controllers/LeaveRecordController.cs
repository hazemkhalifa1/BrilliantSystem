using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.DeleteLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords;
using BrilliantSystem.Application.Features.LeaveRecords.Queries.GetLeaveRecordById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class LeaveRecordController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Leaves.View)]
        [ProducesResponseType(typeof(ApiResponse<LeaveRecordDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<LeaveRecordDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLeaveRecordByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<LeaveRecordDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Leaves.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LeaveRecordDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<LeaveRecordDto>>>> GetLeaveRecords(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllLeaveRecordsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<LeaveRecordDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Leaves.Create)]
        [ProducesResponseType(typeof(ApiResponse<LeaveRecordDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<LeaveRecordDto>>> Create(
            [FromBody] CreateLeaveRecordCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<LeaveRecordDto>.SuccessResult(result, "LeaveRecord created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Leaves.Update)]
        [ProducesResponseType(typeof(ApiResponse<LeaveRecordDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<LeaveRecordDto>>> Update(
            Guid id,
            [FromBody] UpdateLeaveRecordCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<LeaveRecordDto>.SuccessResult(result, "LeaveRecord updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Leaves.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteLeaveRecordCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "LeaveRecord deleted."));
        }
    }
}
