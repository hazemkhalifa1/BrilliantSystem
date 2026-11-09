using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(Guid Id, bool CanViewPrice = false) : IQuery<ProductDto>;
    public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetProductByIdQueryHandler> _logger;
        public GetProductByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetProductByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var productDto = await _unitOfWork.Repository<Product>()
                .Query(p => p.Id == request.Id)
                .AsNoTracking()
                .Select(ProductDto.MapToResponse)
                .FirstOrDefaultAsync(cancellationToken);

            if (productDto == null)
            {
                _logger.LogWarning("Product with Id {ProductId} not found.", request.Id);
                throw new NotFoundException($"Product with Id {request.Id} not found.");
            }

            if (!request.CanViewPrice)
            {
                productDto.PurchasePrice = 0;
                productDto.SellingPrice = 0;
                foreach (var a in productDto.AdditionalItems) a.SellingPrice = 0;
            }

            return productDto;
        }
    }

}
