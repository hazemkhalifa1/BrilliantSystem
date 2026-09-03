using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalEntryById
{
    public class GetJournalEntryByIdQueryHandler : IQueryHandler<GetJournalEntryByIdQuery, JournalEntryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetJournalEntryByIdQueryHandler> _logger;

        public GetJournalEntryByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetJournalEntryByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<JournalEntryDto> Handle(GetJournalEntryByIdQuery request, CancellationToken cancellationToken)
        {
            var Journal = await _unitOfWork.Repository<JournalEntry>()
                .Query(j => j.Id == request.Id)
                .Include(j => j.Lines)
                .Select(JournalEntryDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (Journal is null)
            {
                _logger.LogWarning("Journal Entry with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Journal Entry Not Found");
            }

            return Journal;
        }
    }
}
