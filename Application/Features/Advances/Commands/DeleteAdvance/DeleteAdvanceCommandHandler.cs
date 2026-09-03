using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance
{
    public class DeleteAdvanceCommandHandler : ICommandHandler<DeleteAdvanceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteAdvanceCommandHandler> _logger;

        public DeleteAdvanceCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteAdvanceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteAdvanceCommand request, CancellationToken cancellationToken)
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

                var cash = await _unitOfWork.Repository<Cash>()
                    .Query(mc => mc.Id == oldAdvance.CashId)
                    .Include(c => c.MonetaryCategories)
                    .FirstOrDefaultAsync(cancellationToken);

                if (cash is null)
                {
                    _logger.LogError("Can not found cash with id:{Id}", oldAdvance.CashId);
                    throw new Exception($"Can not found cash with id:{oldAdvance.CashId}");
                }

                cash.Balance += oldAdvance.Amount;

                foreach (var mc in oldAdvance.AdvanceMonetaryCategories)
                {
                    var CashMC = cash.MonetaryCategories.Where(cmc => cmc.Id == mc.MonetaryCategoryId).FirstOrDefault();
                    if (CashMC is null)
                    {
                        _logger.LogError("Can not found Cash Monetary Categories with id:{Id}", request.Id);
                        throw new Exception($"Can not found Cash Monetary Categories with id:{request.Id}");
                    }
                    CashMC.Amount += mc.Amount;
                }

                _unitOfWork.Repository<Advance>().Delete(oldAdvance);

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
