using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.CreateBankAccount
{
    public class CreateBankAccountCommandHandler : ICommandHandler<CreateBankAccountCommand, BankAccountDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountService _accountService;
        private readonly ILogger<CreateBankAccountCommandHandler> _logger;

        public CreateBankAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBankAccountCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<BankAccountDto> Handle(CreateBankAccountCommand request, CancellationToken cancellationToken)
        {
            var bank = await _unitOfWork.Repository<Bank>().Query(b => b.Id == request.BankId).Select(BankDto.FromEntity).FirstOrDefaultAsync(cancellationToken);

            if (bank is null)
            {
                _logger.LogError("Bank with Id {BankId} not found.", request.BankId);
                throw new NotFoundException(nameof(Bank), request.BankId);
            }


            var bankAccount = new BankAccount
            {
                Name = request.Name,
                Balance = request.Balance,
                BankId = request.BankId,
            };

            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var accountId = await _accountService.CreateAccountAsync(0, bankAccount.Name, 0, true, AccountType.Assets, cancellationToken, parentId: bank.AccountId);

                bankAccount.AccountId = accountId;

                await _unitOfWork.Repository<BankAccount>().AddAsync(bankAccount, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Failed to create bank account.");
                    throw new Exception("Failed to create bank account.");
                }

                await trans.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                await trans.RollbackAsync(cancellationToken);
                throw;
            }

            var dto = BankAccountDto.FromEntity.Compile()(bankAccount);
            dto.BankName = bank.Name;
            return dto;
        }
    }
}