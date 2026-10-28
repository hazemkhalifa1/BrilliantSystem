using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductNames
{
    public class GetProductNamesQueryHandler : IQueryHandler<GetProductNamesQuery, List<ProductNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProductNameDto>> Handle(GetProductNamesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Product>().Query();

            if (request.ProductType.HasValue)
            {
                var productType = request.ProductType.Value;
                query = query.Where(p => p.ProductType == productType);
            }

            return await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductNameDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Type = p.ProductType,
                    Description = p.Description,
                    SellingPrice = p.SellingPrice
                })
                .ToListAsync(cancellationToken);
        }
    }
}
