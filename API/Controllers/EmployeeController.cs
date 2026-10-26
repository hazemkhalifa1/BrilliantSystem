using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeesCount;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class EmployeeController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(Guid id, [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeByIdQuery(id, from ?? DateOnly.MinValue, to), cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result));
        }


        [HttpGet("count")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetEmployeesCountQuery(), cancellationToken);
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpGet("names")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<List<EmployeeNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<EmployeeNameDto>>>> GetNames(
            [FromQuery] string? departmentName = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeNamesByDepartmentNameQuery(departmentName), cancellationToken);
            return Ok(ApiResponse<List<EmployeeNameDto>>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeDto>>>> GetEmployees(
            [FromQuery] string? search = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllEmployeesQuery { Search = search, DepartmentId = departmentId, from = from ?? DateOnly.MinValue, to = to, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<EmployeeDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Employees.Create)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create(
            [FromBody] CreateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result, "Employee created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.Update)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(
            Guid id,
            [FromBody] UpdateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result, "Employee updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteEmployeeCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Employee deleted."));
        }
    }
}
