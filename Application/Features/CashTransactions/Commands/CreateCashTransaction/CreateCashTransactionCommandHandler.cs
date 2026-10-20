using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.CashTransactions.Commands.CreateCashTransaction
{
    public class CreateCashTransactionCommandHandler : ICommandHandler<CreateCashTransactionCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateCashTransactionCommandHandler> _logger;
        private readonly ISequenceService _sequenceService;

        public CreateCashTransactionCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCashTransactionCommandHandler> logger, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(CreateCashTransactionCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {
                var cash = await _unitOfWork.Repository<Cash>()
                    .Query(c => c.Id == request.CashId)
                    .Include(c => c.MonetaryCategories)
                    .FirstOrDefaultAsync(cancellationToken);

                if (cash is null)
                {
                    _logger.LogWarning("Cash with Id : {Id} NotFound", request.CashId);
                    throw new NotFoundException("Cash Not Found");
                }

                var cashAccount = await _unitOfWork.Repository<Account>().GetByIdAsync(cash.AccountId, cancellationToken);

                if (cashAccount is null)
                {
                    _logger.LogWarning("Cash Account with Id : {AccountId} NotFound", cash.AccountId);
                    throw new NotFoundException("Cash Account Not Found");
                }

                var cashTransaction = new CashTransaction
                {
                    AccountId = request.AccountId,
                    CashId = request.CashId,
                    Amount = request.Amount,
                    Date = request.Date,
                    AppUserId = request.UserId,
                    Description = request.Description,
                    DocNum = request.DocNum is int docNum && docNum > 0 ? docNum : await _sequenceService.NextAsync(ISequenceService.Doc, cancellationToken),
                    TransactionType = request.TransactionType,
                };

                var account = await _unitOfWork.Repository<Account>().GetByIdAsync(request.AccountId, cancellationToken);

                if (account is null)
                {
                    _logger.LogWarning("Account with Id : {AccountId} NotFound", request.AccountId);
                    throw new NotFoundException("Account Not Found");
                }

                var journalEntry = JournalEntry.Create(
                    request.Date,
                    request.Description,
                    JournalEntrySource.Payroll,
                    request.UserId,
                    cashTransaction.DocNum,
                    cashTransaction.Id);

                if (request.TransactionType == TransactionType.In)
                {
                    journalEntry.AddLine(cash.AccountId, request.Amount, 0, request.Description); // cash account is debited when cash is coming in
                    cashAccount.TotalDr += request.Amount;
                    cash.Balance += request.Amount;

                    journalEntry.AddLine(request.AccountId, 0, request.Amount, request.Description); // account is credited when cash is coming in
                    account.TotalDr += request.Amount;
                }
                else
                {
                    journalEntry.AddLine(cash.AccountId, 0, request.Amount, request.Description); // cash account is credited when cash is going out
                    cashAccount.TotalCr += request.Amount;
                    cash.Balance -= request.Amount;

                    journalEntry.AddLine(request.AccountId, request.Amount, 0, request.Description); // account is debited when cash is going out
                    account.TotalCr += request.Amount;
                }
                await _unitOfWork.Repository<JournalEntry>().AddAsync(journalEntry, cancellationToken);
                await _unitOfWork.Repository<CashTransaction>().AddAsync(cashTransaction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the cash transaction");
                await trans.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
