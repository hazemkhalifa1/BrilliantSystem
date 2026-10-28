using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductCardById
{
    public class GetProductCardByIdQueryHandler : IQueryHandler<GetProductCardByIdQuery, ProductCardDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetProductCardByIdQueryHandler> _logger;

        public GetProductCardByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetProductCardByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductCardDto> Handle(GetProductCardByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.Repository<Product>()
                .Query(p => p.Id == request.Id)
                .Include(p => p.Brand)
                .Include(p => p.Transactions)
                .Include(p => p.ProductWarehouses)
                .Select(ProductCardDto.MapToResponse)
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                _logger.LogError("Product with id : {Id} not found", request.Id);
                throw new NotFoundException("Product not found.");
            }

            if (!request.CanViewPrice)
            {
                product.PurchasePrice = 0;
                product.SellingPrice = 0;
            }

            return product;
        }
    }
}
