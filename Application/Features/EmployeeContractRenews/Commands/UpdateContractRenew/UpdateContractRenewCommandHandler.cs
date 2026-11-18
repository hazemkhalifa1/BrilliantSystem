using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.UpdateContractRenew
{
    public class UpdateContractRenewCommandHandler : ICommandHandler<UpdateContractRenewCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateContractRenewCommandHandler> _logger;

        public UpdateContractRenewCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<UpdateContractRenewCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateContractRenewCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<ContractRenew>()
                .Query()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity is null)
                throw new NotFoundException(nameof(ContractRenew), request.Id);

            var employeeExists = await _unitOfWork.Repository<Employee>()
                .Query()
                .AnyAsync(x => x.Id == request.EmployeeId, cancellationToken);

            if (!employeeExists)
                throw new NotFoundException(nameof(Employee), request.EmployeeId);

            var duplicate = await _unitOfWork.Repository<ContractRenew>()
                .Query()
                .AnyAsync(x => x.Id != request.Id
                               && x.EmployeeId == request.EmployeeId
                               && x.RenewDate == request.RenewDate, cancellationToken);

            if (duplicate)
                throw new ConflictException("Contract renew already exists for this employee on the specified date.");

            request.ApplyTo(entity);

            // A newly uploaded contract replaces the stored one; the previous
            // physical file is removed only after the row is saved successfully.
            var previousFile = entity.FilePath;
            var replaceFile = request.RenewContractFile is not null;

            if (replaceFile)
                entity.FilePath = DocumentSetting.UploadFile(request.RenewContractFile!, "EmployeeContractRenews");

            _unitOfWork.Repository<ContractRenew>().Update(entity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Updating ContractRenew {Id} Failed", request.Id);
                throw new Exception("Error while updating contract renew");
            }

            if (replaceFile && !string.IsNullOrWhiteSpace(previousFile) && previousFile != entity.FilePath)
                DocumentSetting.DeleteFile(previousFile);

            return true;
        }
    }
}
