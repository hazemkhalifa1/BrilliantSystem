using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.DeleteJournalEntry
{
    public class DeleteJournalEntryCommandHandler : ICommandHandler<DeleteJournalEntryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteJournalEntryCommandHandler> _logger;

        public DeleteJournalEntryCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteJournalEntryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteJournalEntryCommand request, CancellationToken cancellationToken)
        {

            var journalEntry = await _unitOfWork.Repository<JournalEntry>().Query(x => x.Id == request.Id).Include(j => j.Lines).FirstOrDefaultAsync(cancellationToken);

            if (journalEntry == null)
            {
                _logger.LogWarning("Journal entry not found.");
                throw new NotFoundException($"Journal entry with ID {request.Id} not found.");
            }

            _unitOfWork.Repository<JournalEntry>().Delete(journalEntry);

            await _unitOfWork.CompleteAsync(cancellationToken);

            _logger.LogInformation("Journal entry deleted successfully.");

            return true;
        }
    }
}
