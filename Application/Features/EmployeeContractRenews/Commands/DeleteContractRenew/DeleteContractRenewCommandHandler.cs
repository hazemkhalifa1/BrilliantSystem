using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.DeleteContractRenew
{
    public class DeleteContractRenewCommandHandler : ICommandHandler<DeleteContractRenewCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteContractRenewCommandHandler> _logger;

        public DeleteContractRenewCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteContractRenewCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteContractRenewCommand request, CancellationToken cancellationToken)
        {
            var contractRenew = await _unitOfWork.Repository<ContractRenew>().GetByIdAsync(request.Id, cancellationToken);

            if (contractRenew is null)
                throw new NotFoundException(nameof(ContractRenew), request.Id);

            _unitOfWork.Repository<ContractRenew>().Delete(contractRenew);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Deleting ContractRenew {Id} Failed", request.Id);
                throw new Exception("Problem saving changes");
            }

            // The row is gone at this point, so the stored contract file has no owner.
            if (!string.IsNullOrWhiteSpace(contractRenew.FilePath))
                DocumentSetting.DeleteFile(contractRenew.FilePath);

            return true;
        }
    }
}
