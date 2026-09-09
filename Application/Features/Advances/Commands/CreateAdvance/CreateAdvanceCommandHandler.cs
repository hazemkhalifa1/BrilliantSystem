using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Commands.CreateAdvance
{
    public class CreateAdvanceCommandHandler : ICommandHandler<CreateAdvanceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateAdvanceCommandHandler> _logger;
        private readonly IDocumentSequenceService _documentSequenceService;

        public CreateAdvanceCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateAdvanceCommandHandler> logger, IDocumentSequenceService documentSequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _documentSequenceService = documentSequenceService;
        }

        public async Task<bool> Handle(CreateAdvanceCommand request, CancellationToken cancellationToken)
        {
            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var lastAdvNum = await _unitOfWork.Repository<Advance>().Query().OrderByDescending(a => a.AdvanceNum).Select(a => a.AdvanceNum).FirstOrDefaultAsync(cancellationToken);
                var entity = new Advance
                {
                    AdvanceNum = lastAdvNum + 1,
                    Amount = request.Amount,
                    CashId = request.CashId,
                    DocNum = request.DocNum is int docNum && docNum > 0 ? docNum : await _documentSequenceService.GetNextDocumentNumberAsync(cancellationToken),
                    Description = request.Description,
                    Date = request.Date == default ? DateOnly.FromDateTime(DateTime.Now) : request.Date,
                    EmployeeName = request.EmployeeName,
                };

                await _unitOfWork.Repository<Advance>().AddAsync(entity, cancellationToken);

                var cash = await _unitOfWork.Repository<Cash>()
                    .Query(mc => mc.Id == request.CashId)
                    .Include(c => c.MonetaryCategories)
                    .FirstOrDefaultAsync(cancellationToken);

                if (cash is null)
                {
                    _logger.LogError("Can not found cash with id:{Id}", request.CashId);
                    throw new Exception($"Can not found cash with id:{request.CashId}");
                }

                cash.Balance -= request.Amount;

                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                _logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
