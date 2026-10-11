using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Banks.Commands.CreateBank
{
    public class CreateBankCommandHandler : ICommandHandler<CreateBankCommand, BankDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateBankCommandHandler> _logger;
        private readonly IAccountService _accountService;

        public CreateBankCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBankCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<BankDto> Handle(CreateBankCommand request, CancellationToken cancellationToken)
        {
            var bank = new Bank { Name = request.Name };
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                bank.AccountId = await _accountService.CreateAccountAsync(11, bank.Name, 3, false, AccountType.Assets, cancellationToken);

                await _unitOfWork.Repository<Bank>().AddAsync(bank, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Failed to create bank.");
                    throw new Exception("Failed to create bank.");
                }

                await trans.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                await trans.RollbackAsync(cancellationToken);
                throw;

            }

            return BankDto.FromEntity.Compile()(bank);
        }
    }
}