using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Commands.UpdateSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;
using BrilliantSystem.Application.Features.SalesDatas.Queries.GetAllSalesData;
using BrilliantSystem.Application.Features.SalesDatas.Queries.GetSalesDataById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class SalesDataController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.View)]
        [ProducesResponseType(typeof(ApiResponse<SalesDataDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<SalesDataDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetSalesDataByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<SalesDataDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.SalesData.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SalesDataDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<SalesDataDto>>>> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllSalesDataQuery
                {
                    Search = search ?? string.Empty,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<SalesDataDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.SalesData.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateSalesDataCommand command,
            CancellationToken cancellationToken)
        {
            if (CurrentUserId == Guid.Empty)
                return Unauthorized(ApiResponse<bool>.FailureResult("Unable to resolve the current user."));

            command.CreatedById = CurrentUserId;

            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Sales data created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateSalesDataCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Sales data updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.SalesData.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteSalesDataCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Sales data deleted."));
        }
    }
}
