using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Banks.Commands.DeleteBank
{
    public class DeleteBankCommandHandler : ICommandHandler<DeleteBankCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteBankCommandHandler> _logger;

        public DeleteBankCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteBankCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteBankCommand request, CancellationToken cancellationToken)
        {
            var bank = await _unitOfWork.Repository<Bank>()
                .Query(b => b.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (bank == null)
            {
                _logger.LogError("Bank with Id {Id} not found.", request.Id);
                throw new Exception($"Bank with Id {request.Id} not found.");
            }

            _unitOfWork.Repository<Bank>().Delete(bank);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            return result > 0;
        }
    }
}