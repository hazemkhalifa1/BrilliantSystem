using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Accounts.Commands.CreateAccount;
using BrilliantSystem.Application.Features.Accounts.Commands.RenameAccount;
using BrilliantSystem.Application.Features.Accounts.Dtos;
using BrilliantSystem.Application.Features.Accounts.Query.GetAccountBranch;
using BrilliantSystem.Application.Features.Accounts.Query.GetChart;
using BrilliantSystem.Application.Features.Accounts.Query.GetLeafAccounts;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class AccountsController : BaseAPIController
    {
        /// <summary>
        /// Returns the full chart of accounts as a tree (or a single subtree when rootId is provided).
        /// </summary>
        [HttpGet("chart")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetChart(
            [FromQuery] Guid? rootId = null,
            CancellationToken cancellationToken = default)
        {
            var chart = await Mediator.Send(new GetChartQuery { RootId = rootId }, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(chart));
        }

        /// <summary>
        /// Returns the ancestry path of an account from itself up to its root.
        /// </summary>
        [HttpGet("{leafId:guid}/branch")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetBranch(Guid leafId, CancellationToken cancellationToken)
        {
            var branch = await Mediator.Send(new GetAccountBranchQuery { LeafId = leafId }, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(branch));
        }

        [HttpGet("leafAccounts")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<LeafAccountsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<LeafAccountsDto>>>> GetLeafAccounts(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLeafAccountsQuery(), cancellationToken);
            return Ok(ApiResponse<List<LeafAccountsDto>>.SuccessResult(result));
        }

        /// <summary>
        /// Creates a new account under the given parent code.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = Permissions.ChartOfAccounts.Create)]
        [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<Guid>>> Create(
            [FromBody] CreateAccountRequest request,
            CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<AccountType>(request.Type, ignoreCase: true, out var type))
            {
                return BadRequest(ApiResponse<Guid>.FailureResult($"Unknown account type '{request.Type}'."));
            }

            var id = await Mediator.Send(new CreateAccountCommand
            {
                ParentCode = request.ParentCode,
                Name = request.Name,
                Level = request.Level ?? 0,
                Type = type
            }, cancellationToken);

            return Ok(ApiResponse<Guid>.SuccessResult(id, "Account created."));
        }

        /// <summary>
        /// Renames an existing account.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.ChartOfAccounts.Update)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<string>>> Rename(
            Guid id,
            [FromBody] RenameAccountRequest request,
            CancellationToken cancellationToken)
        {
            await Mediator.Send(new RenameAccountCommand { Id = id, Name = request.Name }, cancellationToken);
            return Ok(ApiResponse<string>.SuccessResult("Account renamed."));
        }
    }

    public class CreateAccountRequest
    {
        public int ParentCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? Level { get; set; }
        public string Type { get; set; } = nameof(AccountType.Assets);
    }

    public class RenameAccountRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}