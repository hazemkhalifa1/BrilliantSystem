using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.DeleteSupplier
{
    public class DeleteSupplierCommandHandler : IQueryHandler<DeleteSupplierCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public DeleteSupplierCommandHandler(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Supplier>().Query(s => s.Id == request.Id).FirstOrDefaultAsync(cancellationToken);
            if (entity is null)
            {
                _logger.LogError("entity with id {Id} is not found", request.Id);
                throw new Exception($"entity with id {request.Id} is not found");
            }
            _unitOfWork.Repository<Supplier>().Delete(entity);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete supplier");
                throw new Exception("Failed to delete supplier");
            }
            return true;
        }
    }
}
