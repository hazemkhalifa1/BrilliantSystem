using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetEmployeeHiringDocById;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypeById;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    /// <summary>
    /// Self-service endpoints for the Employee Portal. Reuses the exact same
    /// CQRS handlers as the management API, but the employee id ALWAYS comes
    /// from the JWT claims (never from the URL), so an employee can only ever
    /// see their own record, leave records and hiring documents.
    /// </summary>
    public class PortalController : BaseAPIController
    {
        private Guid CurrentEmployeeId =>
            Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub"),
                out var id)
                ? id
                : Guid.Empty;

        [HttpGet("employee")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetMyEmployee([FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeByIdQuery(CurrentEmployeeId, from ?? DateOnly.MinValue, to), cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result));
        }

        [HttpGet("leaves")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LeaveRecordDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<LeaveRecordDto>>>> GetMyLeaveRecords(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetAllLeaveRecordsQuery
            {
                EmployeeId = CurrentEmployeeId,
                Page = page,
                PageSize = pageSize
            }, cancellationToken);
            return Ok(ApiResponse<PagedResult<LeaveRecordDto>>.SuccessResult(result));
        }

        [HttpGet("doc-types/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<HiringDocTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<HiringDocTypeDto>>> GetDocTypeById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetHiringDocTypeByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<HiringDocTypeDto>.SuccessResult(result));
        }

        [HttpGet("docs")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeHiringDocDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeHiringDocDto>>>> GetMyDocs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetAllEmployeeHiringDocsQuery
            {
                EmployeeId = CurrentEmployeeId,
                Page = page,
                PageSize = pageSize
            }, cancellationToken);
            return Ok(ApiResponse<PagedResult<EmployeeHiringDocDto>>.SuccessResult(result));
        }

        [HttpGet("docs/{id:guid}/file")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyDocFile(Guid id, CancellationToken cancellationToken)
        {
            var doc = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);

            if (doc.EmployeeId != CurrentEmployeeId)
                return NotFound(ApiResponse<object>.FailureResult("Document not found."));

            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
                return NotFound(ApiResponse<object>.FailureResult("File not found on server."));

            var stream = new FileStream(doc.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var contentType = Path.GetExtension(doc.FilePath).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
            return File(stream, contentType);
        }
    }
}