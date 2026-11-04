using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Roles.Commands.CreateRole;
using BrilliantSystem.Application.Features.Roles.Commands.DeleteRole;
using BrilliantSystem.Application.Features.Roles.Commands.UpdateRole;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Application.Features.Roles.Queries.GetRoleById;
using BrilliantSystem.Application.Features.Roles.Queries.GetRoles;
using BrilliantSystem.Application.Features.Roles.Queries.GetRolesNames;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class RolesController : BaseAPIController
{
    [HttpGet]
    [Authorize(Policy = Permissions.Roles.View)]
    [ProducesResponseType(typeof(ApiResponse<List<RoleDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRoles(
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetRolesQuery { Search = search }, cancellationToken);
        return Ok(ApiResponse<List<RoleDto>>.SuccessResult(result));
    }

    [HttpGet("names")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetRolesNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetRolesNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Roles.View)]
    [ProducesResponseType(typeof(ApiResponse<RoleDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<RoleDetailsDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetRoleByIdQuery { Id = id }, cancellationToken);
        return Ok(ApiResponse<RoleDetailsDto>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Roles.Create)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Create(
        [FromBody] CreateRoleCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "Role created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Roles.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateRoleCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "Role updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Roles.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteRoleCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Role deleted."));
    }
}