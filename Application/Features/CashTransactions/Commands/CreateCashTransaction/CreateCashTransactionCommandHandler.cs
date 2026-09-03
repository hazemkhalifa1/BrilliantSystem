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

        public CreateCashTransactionCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCashTransactionCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateCashTransactionCommand request, CancellationToken cancellationToken)
        {
            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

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

                var cashTransaction = new CashTransaction
                {
                    AccountId = request.AccountId,
                    CashId = request.CashId,
                    Amount = request.Amount,
                    Date = request.Date,
                    AppUserId = request.UserId,
                    Description = request.Description,
                    DocNum = request.DocNum,
                    TransactionType = request.TransactionType,
                    CashTransactionMonetaryCategories = request.CashTransactionMonetaryCategories
                        .Select(ct =>
                        {
                            var existing = cash.MonetaryCategories
                                .FirstOrDefault(m => m.Id == ct.MonetaryCategoryId);
                            if (existing is null)
                            {
                                _logger.LogError("Can not found Cash Monetary Category with id:{MonetaryCategoryId}", ct.MonetaryCategoryId);
                                throw new NotFoundException($"Can not found Cash Monetary Category with id:{ct.MonetaryCategoryId}");
                            }
                            return new CashTransactionMonetaryCategory
                            {
                                Amount = ct.Amount,
                                MonetaryCategory = existing
                            };
                        }).ToList()
                };

                var journalEntry = JournalEntry.Create(
                    request.Date,
                    request.Description,
                    JournalEntrySource.Payroll,
                    request.UserId,
                    request.DocNum,
                    cashTransaction.Id);

                if (request.TransactionType == TransactionType.In)
                {
                    journalEntry.AddLine(request.AccountId, 0, request.Amount, request.Description);
                    journalEntry.AddLine(cash.AccountId, request.Amount, 0, request.Description);

                    cash.Balance += request.CashTransactionMonetaryCategories.Sum(mc => mc.Amount * mc.Category);

                    foreach (var monetaryCategory in request.CashTransactionMonetaryCategories)
                    {
                        var cashMonetaryCategory = cash.MonetaryCategories.FirstOrDefault(m => m.Id == monetaryCategory.MonetaryCategoryId);

                        if (cashMonetaryCategory is null)
                        {
                            _logger.LogError("Can not found Cash Monetary Category  with id:{MonetaryCategoryId}", monetaryCategory.MonetaryCategoryId);
                            throw new NotFoundException($"Can not found Cash Monetary Category with id:{monetaryCategory.MonetaryCategoryId}");
                        }

                        cashMonetaryCategory.Amount += monetaryCategory.Amount;
                    }
                }
                else
                {
                    journalEntry.AddLine(cash.AccountId, 0, request.Amount, request.Description);
                    journalEntry.AddLine(request.AccountId, request.Amount, 0, request.Description);

                    cash.Balance -= request.CashTransactionMonetaryCategories.Sum(mc => mc.Amount * mc.Category);

                    foreach (var monetaryCategory in request.CashTransactionMonetaryCategories)
                    {
                        var cashMonetaryCategory = cash.MonetaryCategories.FirstOrDefault(m => m.Id == monetaryCategory.MonetaryCategoryId);

                        if (cashMonetaryCategory is null)
                        {
                            _logger.LogError("Can not found Cash Monetary Category  with id:{MonetaryCategoryId}", monetaryCategory.MonetaryCategoryId);
                            throw new NotFoundException($"Can not found Cash Monetary Category with id:{monetaryCategory.MonetaryCategoryId}");
                        }

                        cashMonetaryCategory.Amount -= monetaryCategory.Amount;
                    }
                }

                await _unitOfWork.Repository<CashTransaction>().AddAsync(cashTransaction);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the cash transaction");
                throw;
            }
        }
    }
}
