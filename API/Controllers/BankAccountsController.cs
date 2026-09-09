using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Commands.CreateBankAccount;
using BrilliantSystem.Application.Features.BankAccounts.Commands.DeleteBankAccount;
using BrilliantSystem.Application.Features.BankAccounts.Commands.UpdateBankAccount;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;
using BrilliantSystem.Application.Features.BankAccounts.Queries.GetAllBankAccounts;
using BrilliantSystem.Application.Features.BankAccounts.Queries.GetBankAccountById;
using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class BankAccountsController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.BankAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BankAccountDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetBankAccountByIdQuery { Id = id }, cancellationToken);
            return Ok(ApiResponse<BankAccountDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.BankAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<BankAccountDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<BankAccountDto>>>> GetBankAccounts(
            [FromQuery] Guid? bankId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllBankAccountsQuery { BankId = bankId, Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<BankAccountDto>>.SuccessResult(result));
        }

        [HttpPost]
        [Authorize(Policy = Permissions.BankAccounts.Create)]
        [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BankAccountDto>>> Create(
            [FromBody] CreateBankAccountCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BankAccountDto>.SuccessResult(result, "Bank account created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.BankAccounts.Update)]
        [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<BankAccountDto>>> Update(
            Guid id,
            [FromBody] UpdateBankAccountCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<BankAccountDto>.SuccessResult(result, "Bank account updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.BankAccounts.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteBankAccountCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Bank account deleted."));
        }
    }
}