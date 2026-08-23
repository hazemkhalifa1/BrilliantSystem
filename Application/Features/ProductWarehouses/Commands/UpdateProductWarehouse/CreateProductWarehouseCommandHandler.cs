using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.UpdateProductWarehouse
{
    public class UpdateProductWarehouseCommandHandler : IQueryHandler<UpdateProductWarehouseCommand, ProductWarehouseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateProductWarehouseCommandHandler> _logger;
        public UpdateProductWarehouseCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateProductWarehouseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductWarehouseDto> Handle(UpdateProductWarehouseCommand request, CancellationToken cancellationToken)
        {
            var existingProductWarehouse = await _unitOfWork.Repository<ProductWarehouse>().GetByIdAsync(request.Id, cancellationToken);

            if (existingProductWarehouse == null)
            {
                _logger.LogWarning("ProductWarehouse not found");
                throw new Exception("ProductWarehouse not found");
            }

            if (existingProductWarehouse.ProductId != request.ProductId || existingProductWarehouse.WarehouseId != request.WarehouseId)
            {
                _logger.LogWarning("ProductId or WarehouseId cannot be changed");
                throw new Exception("ProductId or WarehouseId cannot be changed");
            }

            var productName = await _unitOfWork.Repository<Product>().Query(p => p.Id == request.ProductId)
                .Select(p => p.Name)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (productName == null)
            {
                _logger.LogWarning("Product not found");
                throw new Exception("Product not found");

            }

            var warehouseName = await _unitOfWork.Repository<Warehouse>().Query(w => w.Id == request.WarehouseId)
                .Select(w => w.Name)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (warehouseName == null)
            {
                _logger.LogWarning("Warehouse not found");
                throw new Exception("Warehouse not found");
            }

            existingProductWarehouse.Stock = request.Stock;

            _unitOfWork.Repository<ProductWarehouse>().Update(existingProductWarehouse);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);


            if (result < 0)
            {
                _logger.LogWarning("Problem saving changes");
                throw new Exception("Problem saving changes");
            }

            var productWarehouseDto = new ProductWarehouseDto
            {
                Id = existingProductWarehouse.Id,
                ProductName = productName,
                WarehouseName = warehouseName,
                Stock = existingProductWarehouse.Stock
            };

            return productWarehouseDto;
        }
    }
}
