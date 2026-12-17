using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Commands.CreateExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Commands.DeleteExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Application.Features.ExitPermits.Queries.GetAllExitPermits;
using BrilliantSystem.Application.Features.ExitPermits.Queries.GetExitPermitById;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class ExitPermitController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ExitPermitDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ExitPermitDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.ExitPermits.View, Permissions.ProjectExitPermits.View))
                return Forbid();
            var result = await Mediator.Send(new GetExitPermitByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<ExitPermitDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ExitPermitDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<ExitPermitDto>>>> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] Guid? employeeId = null,
            [FromQuery] EmployeeType? type = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
                || User.HasClaim(Permissions.ClaimType, Permissions.ExitPermits.View)
                || ((type == EmployeeType.Projects || (type is null && employeeId.HasValue))
                    && User.HasClaim(Permissions.ClaimType, Permissions.ProjectExitPermits.View));
            if (!canView) return Forbid();

            var result = await Mediator.Send(
                new GetAllExitPermitsQuery
                {
                    Search = search,
                    From = from,
                    To = to,
                    EmployeeId = employeeId,
                    EmployeeType = type,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<ExitPermitDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ExitPermitDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<ExitPermitDto>>> Create(
            [FromBody] CreateExitPermitCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.ExitPermits.Create, Permissions.ProjectExitPermits.Create))
                return Forbid();
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<ExitPermitDto>.SuccessResult(result, "ExitPermit created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateExitPermitCommand command,
            CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.ExitPermits.Update, Permissions.ProjectExitPermits.Update))
                return Forbid();
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "ExitPermit updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            if (!HasAnyPermission(Permissions.ExitPermits.Delete, Permissions.ProjectExitPermits.Delete))
                return Forbid();
            await Mediator.Send(new DeleteExitPermitCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "ExitPermit deleted."));
        }
    }
}
