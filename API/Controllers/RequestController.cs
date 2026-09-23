using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Requests.Queries.GetAllRequests;
using BrilliantSystem.Application.Features.Requests.Queries.GetRequestById;
using BrilliantSystem.Application.Features.Requests.Queries.GetRequestsCount;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    public class RequestController : BaseAPIController
    {
        [HttpGet("count")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<TotalRequestsDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<TotalRequestsDto>>> GetCount(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetRequestsCountQuery(
                    Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                    User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault() ?? string.Empty),
                cancellationToken);
            return Ok(ApiResponse<TotalRequestsDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<RequestDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<RequestDto>>>> GetRequests(
            [FromQuery] Guid departmentId,
            [FromQuery] Guid employeeId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllRequestsQuery
                {
                    EmployeeId = employeeId,
                    RoleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault(),
                    UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<RequestDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<RequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<RequestDto>>> GetRequestById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetRequestByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<RequestDto>.SuccessResult(result));
        }

        [HttpPost("{id:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid id,
            [FromServices] IRequestService requestService,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));
            var result = await requestService.AcceptRequestAsync(id, approverId, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Request accepted."));
        }

        [HttpPost("{id:guid}/reject")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Reject(
            [FromRoute] Guid id,
            [FromServices] IRequestService requestService,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));
            var result = await requestService.RejectRequestAsync(id, approverId, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Request rejected."));
        }
    }
}