using System.Security.Claims;
using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOQRequests.Commands.AcceptBOQRequest;
using BrilliantSystem.Application.Features.BOQRequests.Commands.CreateBOQRequest;
using BrilliantSystem.Application.Features.BOQRequests.Dtos;
using BrilliantSystem.Application.Features.BOQRequests.Queries.GetRequestById;
using BrilliantSystem.Application.Features.Projects.Commands;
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
        private readonly IWebHostEnvironment _env;

        public BOQRequestController(IWebHostEnvironment env)
        {
            _env = env;
        }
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

        [HttpPost("{requestId:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [RequestSizeLimit(52_428_800)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid requestId,
            [FromForm] string? comment,
            [FromForm] string? customerName,
            [FromForm] List<IFormFile>? files,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));

            var roleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty;

            List<ProjectFileInput>? projectFiles = null;
            if (files is { Count: > 0 })
            {
                var root = Path.Combine(_env.ContentRootPath, "uploads", "boqrequests", requestId.ToString());
                Directory.CreateDirectory(root);

                projectFiles = new List<ProjectFileInput>();
                foreach (var file in files)
                {
                    if (file.Length <= 0) continue;

                    var originalName = Path.GetFileName(file.FileName);
                    var stored = $"{Guid.NewGuid():N}{Path.GetExtension(originalName)}";
                    var fullPath = Path.Combine(root, stored);

                    await using (var stream = System.IO.File.Create(fullPath))
                        await file.CopyToAsync(stream, cancellationToken);

                    projectFiles.Add(new ProjectFileInput
                    {
                        FileName = originalName,
                        FilePath = $"uploads/boqrequests/{requestId}/{stored}"
                    });
                }

                if (projectFiles.Count == 0)
                    projectFiles = null;
            }

            try
            {
                var result = await Mediator.Send(new AcceptBOQRequestCommand
                {
                    RequestId = requestId,
                    EmployeeId = approverId,
                    RoleName = roleName,
                    Comment = comment,
                    CustomerName = customerName?.Trim() ?? string.Empty,
                    ProjectFiles = projectFiles
                }, cancellationToken);

                return Ok(ApiResponse<bool>.SuccessResult(result, "BOQ request accepted."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.FailureResult(ex.Message));
            }
        }
    }
}
