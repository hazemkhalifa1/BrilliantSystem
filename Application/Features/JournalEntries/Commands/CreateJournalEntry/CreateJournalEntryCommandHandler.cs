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
        private readonly ISequenceService _sequenceService;

        public CreateJournalEntryCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateJournalEntryCommandHandler> logger, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var docNum = request.DocNum is { } dn && dn > 0
                ? dn
                : await _sequenceService.NextAsync(ISequenceService.Doc, cancellationToken);

            if (request.JournalEntryLines is null || request.JournalEntryLines.Count == 0)
            {
                _logger.LogError("At least one journal entry line is required.");
                throw new ArgumentException("At least one journal entry line is required.");
            }

            var journalEntry = JournalEntry.Create(
                    request.Date,
                    request.Description,
                    request.SourceType,
                    request.CreatedByUserId,
                    docNum,
                    request.SourceId);
            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {

                foreach (var line in request.JournalEntryLines)
                {
                    journalEntry.AddLine(line.AccountId, line.Debit, line.Credit, line.Description);

                    var account = await _unitOfWork.Repository<Account>().GetByIdAsync(line.AccountId, cancellationToken);

                    if (account is null)
                    {
                        _logger.LogError($"Account with ID {line.AccountId} not found.");
                        throw new Exception($"Account with ID {line.AccountId} not found.");
                    }
                    account.TotalDr += line.Debit;
                    account.TotalCr += line.Credit;
                }

                await _unitOfWork.Repository<JournalEntry>().AddAsync(journalEntry, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Creating Journal Entity Failed");
                    throw new Exception("Failed to create Journal Entity");
                }
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception)
            {
                _logger.LogError("An error occurred while creating the journal entry. Rolling back transaction.");
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
