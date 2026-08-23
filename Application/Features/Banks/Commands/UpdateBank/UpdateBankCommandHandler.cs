using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Banks.Commands.UpdateBank
{
    public class UpdateBankCommandHandler : ICommandHandler<UpdateBankCommand, BankDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateBankCommandHandler> _logger;

        public UpdateBankCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateBankCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BankDto> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
        {
            var bank = await _unitOfWork.Repository<Bank>()
                .Query(b => b.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (bank == null)
            {
                _logger.LogError("Bank with Id {Id} not found.", request.Id);
                throw new Exception($"Bank with Id {request.Id} not found.");
            }

            if (bank.Name != request.Name)
            {
                bank.Name = request.Name;

                var accOfBank = await _unitOfWork.Repository<Bank>().Query(a => a.Id == bank.AccountId).FirstOrDefaultAsync(cancellationToken);

                if (accOfBank is null)
                {
                    _logger.LogError("Acc of Bank with Id {Id} not found.", bank.AccountId);
                    throw new Exception($"Acc of Bank with Id {bank.AccountId} not found.");
                }

                accOfBank.Name = request.Name;
            }

            _unitOfWork.Repository<Bank>().Update(bank);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to update the bank.");
                throw new Exception("Failed to update the bank.");
            }

            return BankDto.FromEntity.Compile()(bank);
        }
    }
}