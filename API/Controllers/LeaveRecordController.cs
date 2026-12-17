using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.DeleteLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Commands.UpdateLeaveRecord;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords;
using BrilliantSystem.Application.Features.LeaveRecords.Queries.GetLeaveRecordById;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class LeaveRecordController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<LeaveRecordDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<LeaveRecordDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Leaves.View, Permissions.ProjectLeaves.View))
                return Forbid();
            var result = await Mediator.Send(new GetLeaveRecordByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<LeaveRecordDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LeaveRecordDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<LeaveRecordDto>>>> GetLeaveRecords(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] EmployeeType? type = null,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
                || User.HasClaim(Permissions.ClaimType, Permissions.Leaves.View)
                || (type == EmployeeType.Projects && User.HasClaim(Permissions.ClaimType, Permissions.ProjectLeaves.View));
            if (!canView) return Forbid();

            var result = await Mediator.Send(
                new GetAllLeaveRecordsQuery { Search = search, Page = page, PageSize = pageSize, EmployeeType = type },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<LeaveRecordDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateLeaveRecordCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Leaves.Create, Permissions.ProjectLeaves.Create))
                return Forbid();
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "LeaveRecord created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateLeaveRecordCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Leaves.Update, Permissions.ProjectLeaves.Update))
                return Forbid();
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "LeaveRecord updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.Leaves.Delete, Permissions.ProjectLeaves.Delete))
                return Forbid();
            await Mediator.Send(new DeleteLeaveRecordCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "LeaveRecord deleted."));
        }
    }
}
