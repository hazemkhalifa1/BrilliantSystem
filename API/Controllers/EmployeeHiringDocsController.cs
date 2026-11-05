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
        [Authorize(Policy = Permissions.DocTypes.View)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result));
        }

        [HttpGet("{id:guid}/file")]
        [Authorize(Policy = Permissions.DocTypes.View)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFile(Guid id, CancellationToken cancellationToken)
        {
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
        [Authorize(Policy = Permissions.DocTypes.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeHiringDocDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeHiringDocDto>>>> GetEmployeeHiringDocss(
            [FromQuery] Guid? employeeId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllEmployeeHiringDocsQuery { EmployeeId = employeeId, Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<EmployeeHiringDocDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.DocTypes.Create)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Create(
            [FromForm] CreateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Update)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Update(
            Guid id,
            [FromForm] UpdateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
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
        [Authorize(Policy = Permissions.DocTypes.Update)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<Unit>>> Require(Guid id, CancellationToken cancellationToken)
        {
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
        [Authorize(Policy = Permissions.DocTypes.Update)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> UpdateNotes(
            Guid id,
            [FromBody] UpdateEmployeeHiringDocNotesCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.DocTypes.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteEmployeeHiringDocCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "EmployeeHiringDocs deleted."));
        }
    }
}
