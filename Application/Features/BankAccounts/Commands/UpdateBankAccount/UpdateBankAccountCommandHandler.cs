using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.UpdateBankAccount
{
    public class UpdateBankAccountCommandHandler : ICommandHandler<UpdateBankAccountCommand, BankAccountDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateBankAccountCommandHandler> _logger;

        public UpdateBankAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateBankAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BankAccountDto> Handle(UpdateBankAccountCommand request, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.Repository<Bank>().ExistsAsync(b => b.Id == request.BankId, cancellationToken))
            {
                _logger.LogError("Bank with Id {BankId} not found.", request.BankId);
                throw new NotFoundException(nameof(Bank), request.BankId);
            }

            var bankAccount = await _unitOfWork.Repository<BankAccount>()
                .Query(ba => ba.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (bankAccount == null)
            {
                _logger.LogError("Bank account with Id {Id} not found.", request.Id);
                throw new NotFoundException(nameof(BankAccount), request.Id);
            }

            var accOfBankAcc = await _unitOfWork.Repository<Account>().Query(a => a.Id == bankAccount.AccountId).FirstOrDefaultAsync(cancellationToken);

            if (accOfBankAcc is null)
            {
                _logger.LogError("Can not found account for this BankAccount");
                throw new Exception("Can not found account for this BankAccount");
            }

            if (bankAccount.Name != request.Name)
            {
                bankAccount.Name = request.Name;
                accOfBankAcc.Name = bankAccount.Name;
            }

            if (bankAccount.Balance != request.Balance)
                bankAccount.Balance = request.Balance;

            if (bankAccount.BankId != request.BankId)
            {
                bankAccount.BankId = request.BankId;

                var idOfAccOfBank = await _unitOfWork.Repository<Bank>().Query(a => a.Id == request.BankId).Select(b => b.AccountId).FirstOrDefaultAsync(cancellationToken);

                if (!await _unitOfWork.Repository<Account>().ExistsAsync(a => a.Id == idOfAccOfBank, cancellationToken))
                {
                    _logger.LogError("Can not found account for this Bank.");
                    throw new Exception("Can not found account for this Bank.");
                }

                accOfBankAcc.PearntAccountId = idOfAccOfBank;

            }

            _unitOfWork.Repository<BankAccount>().Update(bankAccount);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to update the bank account.");
                throw new Exception("Failed to update the bank account.");
            }

            var dto = BankAccountDto.FromEntity.Compile()(bankAccount);
            var bankName = await _unitOfWork.Repository<Bank>().Query(b => b.Id == bankAccount.BankId).Select(b => b.Name).FirstOrDefaultAsync(cancellationToken);
            dto.BankName = bankName ?? string.Empty;
            return dto;
        }
    }
}