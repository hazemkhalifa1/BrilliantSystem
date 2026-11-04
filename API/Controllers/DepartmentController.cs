using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Departments.Commands.CreateDepartment;
using BrilliantSystem.Application.Features.Departments.Commands.DeleteDepartment;
using BrilliantSystem.Application.Features.Departments.Commands.UpdateDepartment;
using BrilliantSystem.Application.Features.Departments.Dtos;
using BrilliantSystem.Application.Features.Departments.Queries.GetAllDepartment;
using BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsById;
using BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsNames;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class DepartmentController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Departments.View)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetDepartmentsByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<DepartmentDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Departments.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DepartmentDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<DepartmentDto>>>> GetDepartments(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllDepartmentsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<DepartmentDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Departments.Create)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create(
            [FromBody] CreateDepartmentCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<DepartmentDto>.SuccessResult(result, "Department created."));
        }

        [HttpGet("Name")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetDepartmentsNames(
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetDepartmentsNamesQuery(), cancellationToken);
            return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Departments.Update)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> Update(
            Guid id,
            [FromBody] UpdateDepartmentCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Department updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Departments.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteDepartmentCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Department deleted."));
        }
    }
}
