using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.CreateJournalEntry
{
    public class CreateJournalEntryCommandHandler : ICommandHandler<CreateJournalEntryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateJournalEntryCommandHandler> _logger;

        public CreateJournalEntryCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateJournalEntryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var journalEntry = JournalEntry.Create(
                    request.Date,
                    request.Description,
                    request.SourceType,
                    request.CreatedByUserId,
                    request.Reference,
                    request.SourceId);

            foreach (var line in request.JournalEntryLines)
            {
                journalEntry.AddLine(line.AccountId, line.Debit, line.Credit, line.Description);
            }

            await _unitOfWork.Repository<JournalEntry>().AddAsync(journalEntry, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating Journal Entity Failed");
                throw new Exception("Failed to create Journal Entity");
            }

            return true;
        }
    }
}
