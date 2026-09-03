using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Cashs.Commands.UpdateCash
{
    public class UpdateCashCommandHandler : ICommandHandler<UpdateCashCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateCashCommandHandler> _logger;
        private readonly IAccountService _accountService;

        public UpdateCashCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateCashCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<bool> Handle(UpdateCashCommand request, CancellationToken cancellationToken)
        {
            var oldCash = await _unitOfWork.Repository<Cash>()
                .Query(c => c.Id == request.Id)
                .Include(c => c.MonetaryCategories)
                .FirstOrDefaultAsync(cancellationToken);

            if (oldCash is null)
            {
                _logger.LogError("Can not found cash with id:{Id}", request.Id);
                throw new Exception($"Can not found cash with id:{request.Id}");
            }

            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                if (oldCash.Name != request.Name)
                {
                    oldCash.Name = request.Name;
                    await _accountService.RenameAccountAsync(oldCash.AccountId, request.Name, cancellationToken);
                }

                if (oldCash.Balance != request.Balance)
                    oldCash.Balance = request.Balance;

                var incomingIds = request.MonetaryCategories.Select(r => r.Id).ToList();
                var categoriesRepo = _unitOfWork.Repository<MonetaryCategory>();

                // Remove categories that are no longer present. Marking them Deleted
                // explicitly (instead of severing the relationship) works correctly
                // with the Restrict delete behavior on Cash.MonetaryCategories.
                var toRemove = oldCash.MonetaryCategories
                    .Where(d => !incomingIds.Contains(d.Id))
                    .ToList();

                foreach (var doc in toRemove)
                    categoriesRepo.Delete(doc);

                foreach (var doc in request.MonetaryCategories)
                {
                    var existing = oldCash.MonetaryCategories.FirstOrDefault(d => d.Id == doc.Id);
                    if (existing is not null)
                    {
                        // Update
                        existing.Category = doc.Category;
                        existing.Amount = doc.Balance;
                        existing.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // Add new. Stage it explicitly as Added so EF issues an INSERT
                        // instead of treating it (a client-provided GUID key) as Modified.
                        var newCategory = new MonetaryCategory
                        {
                            Amount = doc.Balance,
                            Category = doc.Category,
                            CashId = oldCash.Id,
                        };
                        await categoriesRepo.AddAsync(newCategory, cancellationToken);
                    }
                }

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Editing {Name} is not completed", request.Name);
                    throw new Exception($"Editing {request.Name} is not completed");
                }
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }

        }
    }
}
