using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance
{
    public class CompleteAdvanceCommandHandler : ICommandHandler<CompleteAdvanceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CompleteAdvanceCommandHandler> _logger;

        public CompleteAdvanceCommandHandler(IUnitOfWork unitOfWork, ILogger<CompleteAdvanceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CompleteAdvanceCommand request, CancellationToken cancellationToken)
        {
            var advance = await _unitOfWork.Repository<Advance>()
                .Query(a => a.Id == request.Id)
                .Include(a => a.AdvanceMonetaryCategories)
                .FirstOrDefaultAsync(cancellationToken);

            if (advance is null)
            {
                _logger.LogError("Can not found advance with id:{Id}", request.Id);
                throw new Exception($"Can not found advance with id:{request.Id}");
            }

            var cash = await _unitOfWork.Repository<Cash>().Query(c => c.Id == advance.CashId).Include(c => c.CashTransactions).Include(c => c.MonetaryCategories).FirstOrDefaultAsync(cancellationToken);

            if (cash is null)
            {
                _logger.LogError("Can not found cash with id:{Id}", advance.CashId);
                throw new Exception($"Can not found cash with id:{advance.CashId}");
            }

            var requestAmount = request.CashTransactionDtos.Sum(ct => ct.Amount);
            var diff = requestAmount - advance.Amount; // موجب = زيادة | سالب = راجع
            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {
                if (diff != 0)
                {
                    cash.Balance -= diff;
                    advance.Amount += diff;
                    foreach (var mc in request.AdvanceMonetaryCategoryDtos)
                    {
                        var advanceMC = advance.AdvanceMonetaryCategories
                            .FirstOrDefault(d => d.MonetaryCategoryId == mc.MonetaryCategoryId);

                        var cashMC = cash.MonetaryCategories
                            .FirstOrDefault(c => c.Id == mc.MonetaryCategoryId);

                        if (cashMC is null)
                            throw new Exception($"Category not found in cash: {mc.MonetaryCategoryId}");

                        if (diff > 0)
                        {
                            if (advanceMC is not null)
                            {
                                advanceMC.Amount += mc.Amount;
                            }
                            else
                            {
                                advance.AdvanceMonetaryCategories.Add(new AdvanceMonetaryCategory
                                {
                                    MonetaryCategoryId = mc.MonetaryCategoryId,
                                    Amount = mc.Amount
                                });
                            }

                            cashMC.Amount -= mc.Amount;
                        }
                        else if (diff < 0)
                        {
                            if (advanceMC is null)
                                throw new Exception($"Category not found in advance: {mc.MonetaryCategoryId}");

                            advanceMC.Amount -= mc.Amount;

                            cashMC.Amount += mc.Amount;
                        }
                    }
                }

                var cashTransaction = new CashTransaction
                {
                    AccountId = cash.AccountId,
                    Amount = advance.Amount,
                    Date = advance.Date,
                    TransactionType = TransactionType.Out,
                    DocNum = advance.DocNum,
                    Description = advance.Description,
                    AppUserId = request.UserId,
                    CashId = advance.CashId,
                    CashTransactionMonetaryCategories = request.AdvanceMonetaryCategoryDtos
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

                var jur = JournalEntry.Create(advance.Date, advance.Description, JournalEntrySource.Payroll, request.UserId, advance.DocNum, advance.Id);

                jur.AddLine(cash.AccountId, 0, advance.Amount, advance.Description);

                foreach (var ct in request.CashTransactionDtos)
                {
                    jur.AddLine(ct.AccountId,
                        ct.TransactionType == TransactionType.In ? ct.Amount : 0,
                        ct.TransactionType == TransactionType.Out ? ct.Amount : 0,
                        ct.Description);
                }
                advance.AdvanceStutas = AdvanceStutas.Completed;
                await _unitOfWork.Repository<JournalEntry>().AddAsync(jur);
                await _unitOfWork.Repository<CashTransaction>().AddAsync(cashTransaction);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Feild completeing Advance with num : {AdvanceNum}", advance.AdvanceNum);
                    throw new Exception($"Feild completeing Advance with num : {advance.AdvanceNum}");
                }

                await trans.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                if (ex is Microsoft.EntityFrameworkCore.DbUpdateException due)
                {
                    foreach (var e in due.Entries)
                    {
                        _logger.LogError("Concurrency entry: {Type} state={State} key={Key}",
                            e.Entity.GetType().Name, e.State, e.Metadata.FindPrimaryKey()?.Properties
                                .Select(p => $"{p.Name}={e.Property(p.Name).CurrentValue}")
                                .Aggregate((a, b) => $"{a}, {b}"));
                    }
                }

                await trans.RollbackAsync(cancellationToken);

                _logger.LogError(ex, ex.Message);

                throw;
            }
        }
    }
}
