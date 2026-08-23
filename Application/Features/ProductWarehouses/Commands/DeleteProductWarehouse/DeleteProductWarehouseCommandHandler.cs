using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.DeleteProductWarehouse
{
    public class DeleteProductWarehouseCommandHandler : IQueryHandler<DeleteProductWarehouseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteProductWarehouseCommandHandler> _logger;

        public DeleteProductWarehouseCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteProductWarehouseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteProductWarehouseCommand request, CancellationToken cancellationToken)
        {
            var productWareHouse = await _unitOfWork.Repository<ProductWarehouse>().Query(p => p.Id == request.Id).FirstOrDefaultAsync(cancellationToken);
            if (productWareHouse == null)
            {
                _logger.LogWarning("ProductWarehouse with Id {Id} not found.", request.Id);
                return false;
            }

            _unitOfWork.Repository<ProductWarehouse>().Delete(productWareHouse);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete ProductWarehouse with Id {Id}.", request.Id);
                return false;
            }

            return true;
        }
    }
}
