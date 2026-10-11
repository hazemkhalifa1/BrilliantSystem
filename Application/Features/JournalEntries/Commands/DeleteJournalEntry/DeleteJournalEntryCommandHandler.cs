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
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var journalEntry = await _unitOfWork.Repository<JournalEntry>()
                    .Query(j => j.Id == request.Id)
                    .Include(j => j.Lines)
                    .FirstOrDefaultAsync(cancellationToken);

                if (journalEntry is null)
                {
                    _logger.LogWarning("Journal entry not found.");
                    throw new NotFoundException($"Journal entry with ID {request.Id} not found.");
                }

                foreach (var line in journalEntry.Lines.ToList())
                {
                    var account = await _unitOfWork.Repository<Account>().GetByIdAsync(line.AccountId, cancellationToken);
                    if (account is not null)
                    {
                        account.TotalDr -= line.DebitAmount < 0 ? account.TotalDr = 0 : account.TotalDr -= line.DebitAmount;

                        account.TotalCr -= line.CreditAmount < 0 ? account.TotalCr = 0 : account.TotalCr -= line.CreditAmount;
                    }
                    _unitOfWork.Repository<JournalEntryLine>().Delete(line);
                }

                _unitOfWork.Repository<JournalEntry>().Delete(journalEntry);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);
                if (result <= 0)
                {
                    _logger.LogError("Deleting Journal Entry Failed");
                    throw new Exception("Failed to delete Journal Entry.");
                }

                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await trans.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}