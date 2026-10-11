using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierCommandHandler : IQueryHandler<CreateSupplierCommand, SupplierDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;
        private readonly IAccountService _accountService;

        public CreateSupplierCommandHandler(IUnitOfWork unitOfWork, ILogger logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<SupplierDto> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateSupplierCommand.ToEntity(request);
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                await _accountService.CreateAccountAsync(411, request.Name, 4, true, AccountType.Assets, cancellationToken);
                await _accountService.CreateAccountAsync(112, request.Name, 4, true, AccountType.Assets, cancellationToken);
                await _unitOfWork.Repository<Supplier>().AddAsync(entity, cancellationToken);
                var result = await _unitOfWork.CompleteAsync(cancellationToken);
                if (result <= 0)
                {
                    _logger.LogError("Failed to create supplier");
                    throw new Exception("Failed to create supplier");
                }
                await trans.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {

                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex.Message);
                throw;

            }
            return SupplierDto.ToDto.Compile()(entity);
        }
    }
}
