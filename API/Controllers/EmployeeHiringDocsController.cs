using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.CreateEmployeeHiringDoc;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDoc;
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
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetEmployeeHiringDocByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result));
        }


        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<EmployeeHiringDocDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<EmployeeHiringDocDto>>>> GetEmployeeHiringDocss(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllEmployeeHiringDocsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<IReadOnlyList<EmployeeHiringDocDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Create(
            [FromBody] CreateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeHiringDocDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeHiringDocDto>>> Update(
            Guid id,
            [FromBody] UpdateEmployeeHiringDocCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeHiringDocDto>.SuccessResult(result, "EmployeeHiringDocs updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteEmployeeHiringDocCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "EmployeeHiringDocs deleted."));
        }
    }
}
