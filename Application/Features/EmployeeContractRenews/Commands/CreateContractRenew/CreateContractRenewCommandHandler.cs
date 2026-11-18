using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.CreateContractRenew
{
    public class CreateContractRenewCommandHandler : ICommandHandler<CreateContractRenewCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateContractRenewCommandHandler> _logger;

        public CreateContractRenewCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<CreateContractRenewCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateContractRenewCommand request, CancellationToken cancellationToken)
        {
            var employeeExists = await _unitOfWork.Repository<Employee>()
                .Query()
                .AnyAsync(x => x.Id == request.EmployeeId, cancellationToken);

            if (!employeeExists)
                throw new NotFoundException(nameof(Employee), request.EmployeeId);

            var alreadyExists = await _unitOfWork.Repository<ContractRenew>()
                .Query()
                .AnyAsync(x => x.EmployeeId == request.EmployeeId && x.RenewDate == request.RenewDate, cancellationToken);

            if (alreadyExists)
                throw new ConflictException("Contract renew already exists for this employee on the specified date.");

            var entity = request.ToEntity();

            if (request.RenewContractFile is not null)
                entity.FilePath = DocumentSetting.UploadFile(request.RenewContractFile, "EmployeeContractRenews");

            await _unitOfWork.Repository<ContractRenew>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating ContractRenew Failed");
                throw new Exception("Error while creating contract renew");
            }

            return true;
        }
    }
}
