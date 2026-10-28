using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Products.Commands
{
    public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, ProductDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateProductCommandHandler> _logger;

        public CreateProductCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            if (await _unitOfWork.Repository<Product>().ExistsAsync(
                    p => p.ExternalCode == request.ExternalCode, cancellationToken))
            {
                _logger.LogError("A product with external code '{ExternalCode}' already exists.", request.ExternalCode);
                throw new ConflictException($"A product with external code '{request.ExternalCode}' already exists.");
            }

            if (await _unitOfWork.Repository<Product>().ExistsAsync(
                    p => p.InternalCode == request.InternalCode, cancellationToken))
            {
                _logger.LogError("A product with internal code '{InternalCode}' already exists.", request.InternalCode);
                throw new ConflictException($"A product with internal code '{request.InternalCode}' already exists.");
            }

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                ExternalCode = request.ExternalCode,
                InternalCode = request.InternalCode,
                PurchasePrice = request.PurchasePrice,
                SellingPrice = request.SellingPrice,
                BrandId = request.BrandId,
                ProductType = Enum.TryParse<ProductType>(request.ProductType, out var productType) ? productType : throw new ArgumentException($"Invalid product type: {request.ProductType}")
            };

            foreach (var warehouseDto in request.ProductWarehouseDtos)
            {
                product.ProductWarehouses.Add(new ProductWarehouse
                {
                    WarehouseId = warehouseDto.WarehouseId,
                    Stock = warehouseDto.Stock
                });
            }

            await _unitOfWork.Repository<Product>().AddAsync(product);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create product");
                throw new Exception("Failed to create product");
            }

            return ProductDto.MapToResponse.Compile()(product);
        }
    }
}
