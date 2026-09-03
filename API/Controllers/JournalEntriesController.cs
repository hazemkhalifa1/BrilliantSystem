using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Commands.CreateJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;
using BrilliantSystem.Application.Features.JournalEntries.Queries.GetAllJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalEntryById;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class JournalEntriesController : BaseAPIController
    {
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateJournalEntryCommand command,
            CancellationToken cancellationToken)
        {
            command.CreatedByUserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Journal entry posted."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<JournalEntryDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetJournalEntryByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<JournalEntryDto>.SuccessResult(result));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<JournalEntryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<JournalEntryDto>>>> GetJournalEntries(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllJournalEntryQuery { Search = search ?? "", Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<JournalEntryDto>>.SuccessResult(result));
        }
    }
}
