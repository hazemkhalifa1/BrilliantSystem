using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class AccountsController : BaseAPIController
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        /// <summary>
        /// Returns the full chart of account   s as a tree (or a single subtree when rootId is provided).
        /// </summary>
        [HttpGet("chart")]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetChart(
            [FromQuery] Guid? rootId = null,
            CancellationToken cancellationToken = default)
        {
            var chart = await _accountService.GetChartAsync(rootId, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(chart));
        }

        /// <summary>
        /// Returns the ancestry path of an account from itself up to its root.
        /// </summary>
        [HttpGet("{leafId:guid}/branch")]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetBranch(Guid leafId, CancellationToken cancellationToken)
        {
            var branch = await _accountService.GetAccountBranch(leafId, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(branch));
        }

        /// <summary>
        /// Creates a new account under the given parent code.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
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

            var id = await _accountService.CreateAccountAsync(
                request.ParentCode,
                request.Name,
                request.Level ?? 0,
                true,
                type,
                cancellationToken);

            return Ok(ApiResponse<Guid>.SuccessResult(id, "Account created."));
        }
        /// <summary>
        /// Renames an existing account.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<string>>> Rename(
            Guid id,
            [FromBody] RenameAccountRequest request,
            CancellationToken cancellationToken)
        {
            await _accountService.RenameAccountAsync(id, request.Name, cancellationToken);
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
