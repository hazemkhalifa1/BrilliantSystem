/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;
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
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {
                if (diff != 0)
                {
                    cash.Balance -= diff;
                    advance.Amount += diff;
                }
                var cashAccount = await _unitOfWork.Repository<Account>().GetByIdAsync(cash.AccountId);

                if (cashAccount is null)
                {
                    _logger.LogError("Can not found Cash Account with id:{AccountId}", cash.AccountId);
                    throw new Exception($"Can not found Cash Account with id:{cash.AccountId}");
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
                };

                var jur = JournalEntry.Create(advance.Date, advance.Description, JournalEntrySource.Payroll, request.UserId, advance.DocNum, advance.Id);

                jur.AddLine(cash.AccountId, 0, advance.Amount, advance.Description);

                cashAccount.TotalCr += advance.Amount;

                foreach (var ct in request.CashTransactionDtos)
                {
                    jur.AddLine(ct.AccountId,
                        ct.TransactionType == TransactionType.In ? ct.Amount : 0,
                        ct.TransactionType == TransactionType.Out ? ct.Amount : 0,
                        ct.Description);

                    var account = await _unitOfWork.Repository<Account>().GetByIdAsync(ct.AccountId);

                    if (account is null)
                    {
                        _logger.LogError("Can not found Account with id:{AccountId}", ct.AccountId);
                        throw new Exception($"Can not found Account with id:{ct.AccountId}");
                    }

                    switch (ct.TransactionType)
                    {
                        case TransactionType.In:
                            account.TotalDr += ct.Amount;
                            break;
                        case TransactionType.Out:
                            account.TotalCr += ct.Amount;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(ct.TransactionType), ct.TransactionType, null);
                    }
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

                await trans.RollbackAsync(cancellationToken);

                _logger.LogError(ex, ex.Message);

                throw;
            }
        }
    }
}

