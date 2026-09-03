using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance
{
    public class UpdateAdvanceCommandHandler : ICommandHandler<UpdateAdvanceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateAdvanceCommandHandler> _logger;

        public UpdateAdvanceCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateAdvanceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateAdvanceCommand request, CancellationToken cancellationToken)
        {
            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var oldAdvance = await _unitOfWork.Repository<Advance>()
                    .Query(a => a.Id == request.Id)
                    .Include(a => a.AdvanceMonetaryCategories)
                    .FirstOrDefaultAsync(cancellationToken);

                if (oldAdvance is null)
                {
                    _logger.LogError("Can not found advance with id:{Id}", request.Id);
                    throw new Exception($"Can not found advance with id:{request.Id}");
                }

                if (oldAdvance.AdvanceStutas != AdvanceStutas.Pending)
                {
                    _logger.LogError("Can not update advance with id:{Id} because it is not pending", request.Id);
                    throw new Exception($"Can not update advance with id:{request.Id} because it is not pending");
                }

                var cash = await _unitOfWork.Repository<Cash>()
                    .Query(mc => mc.Id == request.CashId)
                    .Include(c => c.MonetaryCategories)
                    .FirstOrDefaultAsync(cancellationToken);

                if (cash is null)
                {
                    _logger.LogError("Can not found cash with id:{Id}", request.CashId);
                    throw new Exception($"Can not found cash with id:{request.CashId}");
                }

                if (oldAdvance.Amount != request.Amount)
                {
                    cash.Balance += (oldAdvance.Amount - request.Amount);
                    oldAdvance.Amount = request.Amount;
                }

                if (oldAdvance.DocNum != request.DocNum)
                    oldAdvance.DocNum = request.DocNum;

                if (oldAdvance.Description != request.Description)
                    oldAdvance.Description = request.Description;

                if (oldAdvance.EmployeeName != request.EmployeeName)
                    oldAdvance.EmployeeName = request.EmployeeName;

                if (oldAdvance.Date != request.Date)
                    oldAdvance.Date = request.Date == default ? DateOnly.FromDateTime(DateTime.Now) : request.Date;

                oldAdvance.UpdatedAt = DateTime.Now;

                var incomingIds = request.AdvanceMonetaryCategoryDtos.Select(r => r.MonetaryCategoryId);

                var toRemove = oldAdvance.AdvanceMonetaryCategories
                    .Where(d => !incomingIds.Contains(d.MonetaryCategoryId))
                    .ToList();

                foreach (var mc in toRemove)
                {
                    oldAdvance.AdvanceMonetaryCategories.Remove(mc);
                    var CashMC = cash.MonetaryCategories.Where(cmc => cmc.Id == mc.MonetaryCategoryId).FirstOrDefault();
                    if (CashMC is null)
                    {
                        _logger.LogError("Can not found Cash Monetary Categories with id:{Id}", request.Id);
                        throw new Exception($"Can not found Cash Monetary Categories with id:{request.Id}");
                    }
                    CashMC.Amount += mc.Amount;
                }


                foreach (var mc in request.AdvanceMonetaryCategoryDtos)
                {
                    var existing = oldAdvance.AdvanceMonetaryCategories.FirstOrDefault(d => d.MonetaryCategoryId == mc.MonetaryCategoryId);

                    var CashMC = cash.MonetaryCategories.Where(cmc => cmc.Id == mc.MonetaryCategoryId).FirstOrDefault();

                    if (CashMC is null)
                    {
                        _logger.LogError("Can not found Cash Monetary Categories with id:{Id}", request.Id);
                        throw new Exception($"Can not found Cash Monetary Categories with id:{request.Id}");
                    }

                    if (existing is not null)
                    {
                        var diff = mc.Amount - existing.Amount;
                        if (diff > 0 && CashMC.Amount < diff)
                            throw new Exception($"Insufficient balance in category");

                        CashMC.Amount -= diff;
                        existing.Amount = mc.Amount;
                    }
                    else
                    {
                        if (CashMC.Amount < mc.Amount)
                            throw new Exception($"Insufficient balance in category");

                        CashMC.Amount -= mc.Amount;
                        oldAdvance.AdvanceMonetaryCategories.Add(new AdvanceMonetaryCategory
                        {
                            MonetaryCategoryId = mc.MonetaryCategoryId,
                            Amount = mc.Amount
                        });
                    }
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                await trans.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
