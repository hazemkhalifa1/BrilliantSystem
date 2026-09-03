using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.JournalEntries.Commands.EditJournalEntry
{
    public class EditJournalEntryCommandHandler : ICommandHandler<EditJournalEntryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EditJournalEntryCommandHandler> _logger;

        public EditJournalEntryCommandHandler(IUnitOfWork unitOfWork, ILogger<EditJournalEntryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(EditJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var journalEntry = await _unitOfWork.Repository<JournalEntry>().Query(j => j.Id == request.Id)
                .Include(j => j.Lines)
                .FirstOrDefaultAsync(cancellationToken);

                if (journalEntry == null)
                {
                    _logger.LogWarning("Journal entry not found.");
                    throw new NotFoundException($"Journal entry with ID {request.Id} not found.");
                }

                if (journalEntry.Date != request.Date)
                    journalEntry.Date = request.Date;

                if (journalEntry.Description != request.Description)
                    journalEntry.Description = request.Description;

                if (journalEntry.Reference != request.Reference)
                    journalEntry.Reference = request.Reference;

                if (journalEntry.SourceId != request.SourceId)
                    journalEntry.SourceId = request.SourceId;

                if (journalEntry.SourceType != request.SourceType)
                    journalEntry.SourceType = request.SourceType;

                var toRemove = journalEntry.Lines.Where(l => !request.JournalEntryLines.Any(rl => rl.Id == l.Id)).ToList();

                foreach (var line in toRemove)
                {
                    _unitOfWork.Repository<JournalEntryLine>().Delete(line);
                }

                foreach (var line in journalEntry.Lines)
                {
                    var updatedLine = request.JournalEntryLines.FirstOrDefault(rl => rl.Id == line.Id);
                    if (updatedLine is null)
                    {
                        _logger.LogError("Can not found JournalEntryLine with id:{Id}", request.Id);
                        throw new Exception($"Can not found JournalEntryLine with id:{request.Id}");
                    }
                    if (line.AccountId != updatedLine.AccountId)
                        line.AccountId = updatedLine.AccountId;
                    if (line.DebitAmount != updatedLine.Debit)
                        line.DebitAmount = updatedLine.Debit;
                    if (line.CreditAmount != updatedLine.Credit)
                        line.CreditAmount = updatedLine.Credit;
                    if (line.Description != updatedLine.Description)
                        line.Description = updatedLine.Description;
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                await trans.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {

                await trans.RollbackAsync(cancellationToken);

                _logger.LogError(ex, ex.Message);

                throw;
            }
            return true;
        }
    }
}
