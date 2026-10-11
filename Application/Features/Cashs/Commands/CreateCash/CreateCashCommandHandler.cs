using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Cashs.Commands.CreateCash
{
    public class CreateCashCommandHandler : ICommandHandler<CreateCashCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateCashCommandHandler> _logger;
        private readonly IAccountService _accountService;

        public CreateCashCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCashCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<bool> Handle(CreateCashCommand request, CancellationToken cancellationToken)
        {
            var cash = new Cash
            {
                Name = request.Name,
                Balance = request.Balance,
                MonetaryCategories = request.MonetaryCategories.Select(m => new MonetaryCategory { Amount = m.Balance, Category = m.Category }).ToList(),
            };

            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {
                var accId = await _accountService.CreateAccountAsync(111, request.Name, 4, true, AccountType.Assets, cancellationToken);

                cash.AccountId = accId;

                await _unitOfWork.Repository<Cash>().AddAsync(cash, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Creating {Name} is not completed", request.Name);
                    throw new Exception($"Creating {request.Name} is not completed");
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
