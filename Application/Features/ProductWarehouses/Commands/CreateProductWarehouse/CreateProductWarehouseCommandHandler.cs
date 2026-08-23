using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Commands.CreateProductWarehouse
{
    public class CreateProductWarehouseCommandHandler : IQueryHandler<CreateProductWarehouseCommand, ProductWarehouseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateProductWarehouseCommandHandler> _logger;
        public CreateProductWarehouseCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateProductWarehouseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductWarehouseDto> Handle(CreateProductWarehouseCommand request, CancellationToken cancellationToken)
        {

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

            var productWarehouse = new ProductWarehouse
            {
                ProductId = request.ProductId,
                WarehouseId = request.WarehouseId,
                Stock = request.Stock
            };

            await _unitOfWork.Repository<ProductWarehouse>().AddAsync(productWarehouse, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);


            if (result < 0)
            {
                _logger.LogWarning("Problem saving changes");
                throw new Exception("Problem saving changes");
            }

            var productWarehouseDto = new ProductWarehouseDto
            {
                Id = productWarehouse.Id,
                ProductName = productName,
                WarehouseName = warehouseName,
                Stock = productWarehouse.Stock
            };

            return productWarehouseDto;
        }
    }
}
