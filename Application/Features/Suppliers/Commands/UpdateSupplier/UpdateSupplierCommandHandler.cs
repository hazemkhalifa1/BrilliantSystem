using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.UpdateSupplier
{
    public class UpdateSupplierCommandHandler : IQueryHandler<UpdateSupplierCommand, SupplierDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public UpdateSupplierCommandHandler(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SupplierDto> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {

            var entity = await _unitOfWork.Repository<Supplier>().Query(s => s.Id == request.Id).FirstOrDefaultAsync(cancellationToken);

            UpdateSupplierCommand.ToEntity(request, ref entity);
            await _unitOfWork.Repository<Supplier>().AddAsync(entity, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create supplier");
                throw new Exception("Failed to create supplier");
            }
            return SupplierDto.ToDto.Compile()(entity);
        }
    }
}
