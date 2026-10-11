using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Cashs.Commands.DeleteCash
{
    public class DeleteCashCommandHandler : ICommandHandler<DeleteCashCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteCashCommandHandler> _logger;
        private readonly IAccountService _accountService;

        public DeleteCashCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteCashCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<bool> Handle(DeleteCashCommand request, CancellationToken cancellationToken)
        {
            var oldCash = await _unitOfWork.Repository<Cash>()
                .Query(c => c.Id == request.Id)
                .Include(c => c.MonetaryCategories)
                .Include(c => c.Account)
                .FirstOrDefaultAsync(cancellationToken);

            if (oldCash is null)
            {
                _logger.LogError("Can not found cash with id:{Id}", request.Id);
                throw new Exception($"Can not found cash with id:{request.Id}");
            }

            oldCash.MonetaryCategories.Clear();

            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                _unitOfWork.Repository<Cash>().Delete(oldCash);
                _unitOfWork.Repository<Account>().Delete(oldCash.Account);
                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Deleting {Name} is not completed", oldCash.Name);
                    throw new Exception($"Deleting {oldCash.Name} is not completed");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                await trans.RollbackAsync(cancellationToken);
                throw;
            }

        }
    }
}
