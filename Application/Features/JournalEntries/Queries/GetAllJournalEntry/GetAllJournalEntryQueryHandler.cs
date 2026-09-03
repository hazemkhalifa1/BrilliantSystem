using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetAllJournalEntry
{
    public class GetAllJournalEntryQueryHandler : IQueryHandler<GetAllJournalEntryQuery, PagedResult<JournalEntryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllJournalEntryQueryHandler> _logger;

        public GetAllJournalEntryQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllJournalEntryQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<JournalEntryDto>> Handle(GetAllJournalEntryQuery request, CancellationToken cancellationToken)
        {
            var search = request.Search?.Trim() ?? string.Empty;

            var query = _unitOfWork.Repository<JournalEntry>().Query();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(j =>
                    (j.CreatedByUser.FirstName + " " + j.CreatedByUser.LastName).Contains(search)
                    || (j.Description != null && j.Description.Contains(search))
                    || j.Lines.Any(l =>
                        (l.Description != null && l.Description.Contains(search))
                        || (l.Account != null && l.Account.Name.Contains(search))));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var journalEntries = await query
                .Include(j => j.CreatedByUser)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(JournalEntryDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<JournalEntryDto>
            {
                Items = journalEntries,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
