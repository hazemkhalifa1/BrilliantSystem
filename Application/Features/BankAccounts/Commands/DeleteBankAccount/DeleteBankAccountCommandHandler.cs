using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BankAccounts.Commands.DeleteBankAccount
{
    public class DeleteBankAccountCommandHandler : ICommandHandler<DeleteBankAccountCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteBankAccountCommandHandler> _logger;

        public DeleteBankAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteBankAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteBankAccountCommand request, CancellationToken cancellationToken)
        {
            var bankAccount = await _unitOfWork.Repository<BankAccount>()
                .Query(ba => ba.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (bankAccount == null)
            {
                _logger.LogError("Bank account with Id {Id} not found.", request.Id);
                throw new NotFoundException(nameof(BankAccount), request.Id);
            }

            _unitOfWork.Repository<BankAccount>().Delete(bankAccount);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            return result > 0;
        }
    }
}