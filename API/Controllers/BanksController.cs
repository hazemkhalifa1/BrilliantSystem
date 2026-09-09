using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Commands.CreateBank;
using BrilliantSystem.Application.Features.Banks.Commands.DeleteBank;
using BrilliantSystem.Application.Features.Banks.Commands.UpdateBank;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Application.Features.Banks.Queries.GetAllBanks;
using BrilliantSystem.Application.Features.Banks.Queries.GetBankById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class BanksController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Banks.View)]
        [ProducesResponseType(typeof(ApiResponse<BankDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BankDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetBankByIdQuery { Id = id }, cancellationToken);
            return Ok(ApiResponse<BankDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Banks.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<BankDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<BankDto>>>> GetBanks(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllBanksQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<BankDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Banks.Create)]
        [ProducesResponseType(typeof(ApiResponse<BankDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BankDto>>> Create(
            [FromBody] CreateBankCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BankDto>.SuccessResult(result, "Bank created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Banks.Update)]
        [ProducesResponseType(typeof(ApiResponse<BankDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BankDto>>> Update(
            Guid id,
            [FromBody] UpdateBankCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BankDto>.SuccessResult(result, "Bank updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Banks.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteBankCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Bank deleted."));
        }
    }
}