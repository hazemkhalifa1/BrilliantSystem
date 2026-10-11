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

            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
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

                if (request.DocNum.HasValue)
                    journalEntry.DocNum = request.DocNum.Value;

                if (journalEntry.Description != request.Description)
                    journalEntry.Description = request.Description;


                if (journalEntry.SourceId != request.SourceId)
                    journalEntry.SourceId = request.SourceId;

                if (journalEntry.SourceType != request.SourceType)
                    journalEntry.SourceType = request.SourceType;

                var toRemove = journalEntry.Lines.Where(l => !request.JournalEntryLines.Any(rl => rl.Id == l.Id)).ToList();

                foreach (var line in toRemove)
                {
                    var account = await _unitOfWork.Repository<Account>().GetByIdAsync(line.AccountId, cancellationToken);
                    if (account is not null)
                    {
                        account.TotalDr -= line.DebitAmount;
                        account.TotalCr -= line.CreditAmount;
                    }
                    _unitOfWork.Repository<JournalEntryLine>().Delete(line);
                }

                foreach (var line in journalEntry.Lines)
                {
                    var updatedLine = request.JournalEntryLines.FirstOrDefault(rl => rl.Id == line.Id);
                    if (updatedLine is null)
                        continue;

                    var account = line.AccountId == updatedLine.AccountId
                        ? await _unitOfWork.Repository<Account>().GetByIdAsync(updatedLine.AccountId, cancellationToken)
                        : null;

                    if (line.AccountId == updatedLine.AccountId)
                    {
                        if (account is not null)
                        {
                            account.TotalDr += updatedLine.Debit - line.DebitAmount;
                            account.TotalCr += updatedLine.Credit - line.CreditAmount;
                        }

                        if (line.DebitAmount != updatedLine.Debit)
                            line.DebitAmount = updatedLine.Debit;
                        if (line.CreditAmount != updatedLine.Credit)
                            line.CreditAmount = updatedLine.Credit;
                    }
                    else
                    {
                        var oldAccount = await _unitOfWork.Repository<Account>().GetByIdAsync(line.AccountId, cancellationToken);
                        if (oldAccount is not null)
                        {
                            oldAccount.TotalDr -= line.DebitAmount;
                            oldAccount.TotalCr -= line.CreditAmount;
                        }

                        var newAccount = await _unitOfWork.Repository<Account>().GetByIdAsync(updatedLine.AccountId, cancellationToken);
                        if (newAccount is null)
                        {
                            _logger.LogError($"Account with ID {updatedLine.AccountId} not found.");
                            throw new NotFoundException($"Account with ID {updatedLine.AccountId} not found.");
                        }
                        newAccount.TotalDr += updatedLine.Debit;
                        newAccount.TotalCr += updatedLine.Credit;

                        if (line.AccountId != updatedLine.AccountId)
                            line.AccountId = updatedLine.AccountId;
                        if (line.DebitAmount != updatedLine.Debit)
                            line.DebitAmount = updatedLine.Debit;
                        if (line.CreditAmount != updatedLine.Credit)
                            line.CreditAmount = updatedLine.Credit;
                    }

                    if (line.Description != updatedLine.Description)
                        line.Description = updatedLine.Description;
                }

                foreach (var newLine in request.JournalEntryLines.Where(rl => rl.Id == Guid.Empty))
                {
                    //journalEntry.AddLine(newLine.AccountId, newLine.Debit, newLine.Credit, newLine.Description);
                    var Line = JournalEntryLine.Create(journalEntry.Id, newLine.AccountId, newLine.Debit, newLine.Credit, newLine.Description);
                    var account = await _unitOfWork.Repository<Account>().GetByIdAsync(newLine.AccountId, cancellationToken);
                    if (account is null)
                    {
                        _logger.LogError($"Account with ID {newLine.AccountId} not found.");
                        throw new NotFoundException($"Account with ID {newLine.AccountId} not found.");
                    }
                    account.TotalDr += newLine.Debit;
                    account.TotalCr += newLine.Credit;
                    await _unitOfWork.Repository<JournalEntryLine>().AddAsync(Line, cancellationToken);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                await trans.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {

                await trans.RollbackAsync(cancellationToken);
                if (ex is DbUpdateException due)
                {
                    foreach (var e in due.Entries)
                    {
                        _logger.LogError("Concurrency entry: {Type} state={State} key={Key}",
                            e.Entity.GetType().Name, e.State, e.Metadata.FindPrimaryKey()?.Properties
                                .Select(p => $"{p.Name}={e.Property(p.Name).CurrentValue}")
                                .Aggregate((a, b) => $"{a}, {b}"));
                    }
                }
                _logger.LogError(ex, ex.Message);

                throw;
            }
            return true;
        }
    }
}
