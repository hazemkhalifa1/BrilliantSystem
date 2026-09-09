using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Roles.Dtos;
using BrilliantSystem.Application.Features.Roles.Queries.GetAllPermissions;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class PermissionsController : BaseAPIController
{
    [HttpGet]
    [Authorize(Policy = Permissions.Roles.View)]
    [ProducesResponseType(typeof(ApiResponse<List<PermissionGroupDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<PermissionGroupDto>>>> GetPermissions(
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllPermissionsQuery(), cancellationToken);
        return Ok(ApiResponse<List<PermissionGroupDto>>.SuccessResult(result));
    }
}