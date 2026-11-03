using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Users.Commands.CreateUser;
using BrilliantSystem.Application.Features.Users.Commands.DeleteUser;
using BrilliantSystem.Application.Features.Users.Commands.ResetPassword;
using BrilliantSystem.Application.Features.Users.Commands.UpdateUser;
using BrilliantSystem.Application.Features.Users.Dtos;
using BrilliantSystem.Application.Features.Users.Queries.GetUserById;
using BrilliantSystem.Application.Features.Users.Queries.GetUsers;
using BrilliantSystem.Application.Features.Users.Queries.GetUsersNames;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class UsersController : BaseAPIController
{
    [HttpGet]
    [Authorize(Policy = Permissions.Users.View)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetUsers(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetUsersQuery { Search = search, Page = page, PageSize = pageSize },
            cancellationToken);
        return Ok(ApiResponse<PagedResult<UserDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Users.View)]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetUserByIdQuery { Id = id }, cancellationToken);
        return Ok(ApiResponse<UserDto>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Users.Create)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Create(
        [FromBody] CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "User created."));
    }

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Users.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetUsersNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetUsersNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Users.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        command.CurrentUserId = CurrentUserId;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "User updated."));
    }

    [HttpPost("{id:guid}/reset-password")]
    [Authorize(Policy = Permissions.Users.Update)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> ResetPassword(
        Guid id,
        [FromBody] ResetUserPasswordCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Password reset."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Users.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteUserCommand { Id = id, CurrentUserId = CurrentUserId }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "User deleted."));
    }
}