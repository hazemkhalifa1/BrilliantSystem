using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Requests.Commands.AcceptRequest;
using BrilliantSystem.Application.Features.Requests.Commands.RejectRequest;
using BrilliantSystem.Application.Features.Requests.Queries.GetAllRequests;
using BrilliantSystem.Application.Features.Requests.Queries.GetRequestById;
using BrilliantSystem.Application.Features.Requests.Queries.GetRequestsCount;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    public class RequestController : BaseAPIController
    {
        public class AddOrderAcceptPayload
        {
            public List<Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest.UpdateAddOrderItemDto>? Items { get; set; }
            public bool ConfirmPriceChanges { get; set; }
        }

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

        /// <summary>
        /// Uploads the supporting document (PDF / image) of the decision for the
        /// workflow step that is currently awaiting approval.
        /// </summary>
        [HttpPost("{id:guid}/attachment")]
        [Authorize(Policy = Permissions.Requests.View)]
        [RequestSizeLimit(52_428_800)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<string>>> UploadAttachment(
            [FromRoute] Guid id,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return BadRequest(ApiResponse<string>.FailureResult("No file was provided."));

            var url = await Mediator.Send(
                new Application.Features.Requests.Commands.UploadRequestAttachment.UploadRequestAttachmentCommand
                {
                    RequestId = id,
                    File = file
                },
                cancellationToken);

            return Ok(ApiResponse<string>.SuccessResult(url, "Attachment uploaded."));
        }

        [HttpPost("{id:guid}/accept")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Accept(
            [FromRoute] Guid id,
            [FromQuery] string? comment,
            [FromBody] AddOrderAcceptPayload? payload,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));
            var roleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault();
            // If caller supplied add-order items payload and the request is of type AddOrderRequest
            if (payload is not null)
            {
                var req = await Mediator.Send(new GetRequestByIdQuery(id), cancellationToken);
                if (req.RequestType == Domain.Enums.RequestType.AddOrderRequest)
                {
                    // Map payload to application command and dispatch AddOrder-specific accept
                    var cmd = new Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest.AcceptAddOrderRequestCommand
                    {
                        RequestId = id,
                        UserId = approverId,
                        RoleName = roleName ?? string.Empty,
                        Comment = comment,
                        ConfirmPriceChanges = payload.ConfirmPriceChanges,
                        Items = payload.Items?.Select(i => new UpdateAddOrderItemDto { OrderItemId = i.OrderItemId, NewPrice = i.NewPrice }).ToList() ?? new List<UpdateAddOrderItemDto>()
                    };

                    var result1 = await Mediator.Send(cmd, cancellationToken);
                    return Ok(ApiResponse<bool>.SuccessResult(result1, "Request accepted."));
                }
            }

            var result = await Mediator.Send(new AcceptRequestCommand(id, approverId, roleName, comment), cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Request accepted."));
        }

        [HttpPost("{id:guid}/reject")]
        [Authorize(Policy = Permissions.Requests.View)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Reject(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var approverId = CurrentUserId;
            if (approverId == Guid.Empty)
                return BadRequest(ApiResponse<bool>.FailureResult("Unable to resolve approver identity."));
            var roleName = User.FindAll(ClaimTypes.Role).Select(c => c.Value).FirstOrDefault();
            var result = await Mediator.Send(new RejectRequestCommand(id, approverId, roleName), cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Request rejected."));
        }
    }
}