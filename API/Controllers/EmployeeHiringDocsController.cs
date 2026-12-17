using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.CreateEmployeeHiringDoc;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDoc;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDocNotes;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.DeleteEmployeeHiringDoc;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetEmployeeHiringDocById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class EmployeeHiringDocsController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.View, Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var result = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result));
        }

        [HttpGet("{id:guid}/file")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFile(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.View, Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var doc = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);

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


        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeHiringDocDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeHiringDocDto>>>> GetEmployeeHiringDocss(
            [FromQuery] Guid? employeeId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            if (!HasAnyPermission(Permissions.DocTypes.View, Permissions.Employees.View, Permissions.ProjectEmployees.View))
                return Forbid();

            var result = await Mediator.Send(
                new GetAllEmployeeHiringDocsQuery { EmployeeId = employeeId, Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<EmployeeHiringDocDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Create(
            [FromForm] CreateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.Create, Permissions.DocTypes.Update, Permissions.Employees.Update, Permissions.ProjectEmployees.Update))
                return Forbid();

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Update(
            Guid id,
            [FromForm] UpdateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.Update, Permissions.Employees.Update, Permissions.ProjectEmployees.Update))
                return Forbid();

            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs updated."));
        }

        /// <summary>
        /// Reverts a "no need" placeholder back to a required (missing) document
        /// by removing the placeholder record. Real uploaded documents are not
        /// affected here — deleting those goes through the ordinary DELETE.
        /// </summary>
        [HttpPut("{id:guid}/require")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<Unit>>> Require(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.Update, Permissions.Employees.Update, Permissions.ProjectEmployees.Update))
                return Forbid();

            var doc = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);

            if (!doc.NoNeed)
                return Conflict(ApiResponse<object>.FailureResult("Document is not marked as 'no need'."));

            await Mediator.Send(new DeleteEmployeeHiringDocCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Document is required again."));
        }

        /// <summary>
        /// Updates only the notes of an existing doc record (an uploaded file
        /// or a "no need" placeholder) without touching its stored file.
        /// </summary>
        [HttpPut("{id:guid}/notes")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> UpdateNotes(
            Guid id,
            [FromBody] UpdateEmployeeHiringDocNotesCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.Update, Permissions.Employees.Update, Permissions.ProjectEmployees.Update))
                return Forbid();

            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.DocTypes.Delete, Permissions.Employees.Delete, Permissions.ProjectEmployees.Delete))
                return Forbid();

            await Mediator.Send(new DeleteEmployeeHiringDocCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "EmployeeHiringDocs deleted."));
        }
    }
}
