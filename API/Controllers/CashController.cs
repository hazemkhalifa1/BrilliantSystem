using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Cashs.Commands.CreateCash;
using BrilliantSystem.Application.Features.Cashs.Commands.DeleteCash;
using BrilliantSystem.Application.Features.Cashs.Commands.UpdateCash;
using BrilliantSystem.Application.Features.Cashs.Dto;
using BrilliantSystem.Application.Features.Cashs.Queries.GetAllCashs;
using BrilliantSystem.Application.Features.Cashs.Queries.GetCashById;
using BrilliantSystem.Application.Features.CashTransactions.Commands.CreateCashTransaction;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class CashController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.View)]
        [ProducesResponseType(typeof(ApiResponse<CashDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CashDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetCashByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<CashDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Cash.View)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CashDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<CashDto>>>> GetCashs(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllCashsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<IReadOnlyList<CashDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Cash.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateCashCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateCashCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteCashCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Cash deleted."));
        }

        [HttpPost("{id:guid}/transactions")]
        [Authorize(Policy = Permissions.Cash.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> CreateTransaction(
            Guid id,
            [FromBody] CreateCashTransactionCommand command,
            CancellationToken cancellationToken)
        {
            command.CashId = id;
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash transaction created."));
        }
    }
}
