using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalLines
{
    public class GetJournalLinesQueryHandler : IQueryHandler<GetJournalLinesQuery, PagedResult<JournalLineResultDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;

        public GetJournalLinesQueryHandler(IUnitOfWork unitOfWork, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _accountService = accountService;
        }

        public async Task<PagedResult<JournalLineResultDto>> Handle(GetJournalLinesQuery request, CancellationToken cancellationToken)
        {
            var search = request.Search?.Trim() ?? string.Empty;

            var query = _unitOfWork.Repository<JournalEntryLine>().Query()
                .Include(l => l.JournalEntry)
                    .ThenInclude(j => j.CreatedByUser)
                .Include(l => l.Account)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(l =>
                    (l.Account != null && l.Account.Name.Contains(search))
                    || (l.Description != null && l.Description.Contains(search))
                    || (l.JournalEntry.Description != null && l.JournalEntry.Description.Contains(search))
                    || (l.JournalEntry.CreatedByUser != null
                        && (l.JournalEntry.CreatedByUser.FirstName + " " + l.JournalEntry.CreatedByUser.LastName).Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var lines = await query
                .OrderByDescending(l => l.JournalEntry.Date)
                .ThenByDescending(l => l.JournalEntry.EntryNumber)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var result = new List<JournalLineResultDto>(lines.Count);

            foreach (var l in lines)
            {
                _accountService.GetAccountBranch(l.AccountId, out var pa, out var sa, out var ma, cancellationToken);

                result.Add(new JournalLineResultDto
                {
                    JournalEntryId = l.JournalEntryId,
                    EntryNumber = l.JournalEntry.EntryNumber,
                    DocNum = l.JournalEntry.DocNum,
                    Date = l.JournalEntry.Date,
                    Description = l.JournalEntry.Description,
                    SourceType = l.JournalEntry.SourceType.ToString(),
                    PostedByUserName = l.JournalEntry.CreatedByUser.FirstName,
                    AccountId = l.AccountId,
                    AccountName = l.Account.Name,
                    PartialAccountName = pa,
                    SubAccountName = sa,
                    MainAccountName = ma,
                    DebitAmount = l.DebitAmount,
                    CreditAmount = l.CreditAmount,
                    LineDescription = l.Description
                });
            }

            return new PagedResult<JournalLineResultDto>
            {
                Items = result,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
