using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CancelLeaveRecordRequest;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CreateLeaveRecordRequest;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Dtos;
using BrilliantSystem.Application.Features.LeaveRecordRequests.Queries;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Self-service endpoints that let an employee submit a leave request and
    /// cancel one that is still pending (not yet accepted). The employee id
    /// always comes from the JWT claims, never from the request body.
    /// </summary>
    public class LeaveRequestController : BaseAPIController
    {
        private Guid CurrentEmployeeId =>
            Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub"),
                out var id)
                ? id
                : Guid.Empty;

        [HttpPost("create")]
        [Authorize(Policy = Permissions.LeaveRequests.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateLeaveRecordRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Leave request submitted."));
        }

        [HttpPost("cancel")]
        [Authorize(Policy = Permissions.LeaveRequests.Cancel)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Cancel(
            [FromBody] CancelLeaveRecordRequestCommand command,
            CancellationToken cancellationToken)
        {
            command.EmployeeId = CurrentEmployeeId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Leave request cancelled."));
        }

        [HttpGet("{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<LeaveRecordRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<LeaveRecordRequestDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLeaveRequestQuery { RequestId = requestId, UserId = CurrentUserId }, cancellationToken);
            return Ok(ApiResponse<LeaveRecordRequestDto>.SuccessResult(result));
        }
    }
}