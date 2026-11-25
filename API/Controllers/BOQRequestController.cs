using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOQRequests.Commands.CreateBOQRequest;
using BrilliantSystem.Application.Features.BOQRequests.Dtos;
using BrilliantSystem.Application.Features.BOQRequests.Queries.GetRequestById;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Entry point for the existing BOQ request feature. It exposes the
    /// <see cref="CreateBOQRequestCommand"/> so a sales-data row can be turned
    /// into a workflow-driven request, plus the composite read model used by
    /// the BOQ Request Details page. The requester is always the employee
    /// behind the current JWT, never a value supplied by the browser.
    /// </summary>
    public class BOQRequestController : BaseAPIController
    {
        [HttpPost("create")]
        [Authorize(Policy = Permissions.BOQRequests.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateBOQRequestCommand command,
            CancellationToken cancellationToken)
        {
            // Prefer the employee claim; fall back to the user id so accounts
            // linked through Employee.ApplicationUserId still resolve.
            var employeeId = CurrentEmployeeId != Guid.Empty ? CurrentEmployeeId : CurrentUserId;
            if (employeeId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve the requesting employee."));

            command.EmployeeId = employeeId;

            try
            {
                var result = await Mediator.Send(command, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResult(result, "BOQ request submitted."));
            }
            catch (KeyNotFoundException ex)
            {
                // Missing employee link or a BOQ workflow that has not been
                // configured yet: surface the reason instead of a generic 500.
                return BadRequest(ApiResponse<bool>.FailureResult(ex.Message));
            }
        }

        [HttpGet("{requestId:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<BOQRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BOQRequestDto>>> GetByRequestId(
            Guid requestId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await Mediator.Send(new GetRequestByIdQuery(requestId), cancellationToken);
                return Ok(ApiResponse<BOQRequestDto>.SuccessResult(result));
            }
            catch (KeyNotFoundException ex)
            {
                // The query throws when the request or its linked sales data
                // no longer exists; report it as 404 instead of a generic 500.
                return NotFound(ApiResponse<object>.FailureResult(ex.Message));
            }
        }
    }
}
