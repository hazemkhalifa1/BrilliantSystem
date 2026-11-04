using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetProductCategoriesNames
{
    public class GetProductCategoriesNamesQueryHandler : IQueryHandler<GetProductCategoriesNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductCategoriesNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetProductCategoriesNamesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<ProductCategory>().Query();

            if (request.BrandId.HasValue && request.BrandId.Value != Guid.Empty)
            {
                query = query.Where(c => c.BrandId == request.BrandId.Value);
            }

            var categoryNames = await query
                .OrderBy(c => c.Name)
                .Select(c => new ItemNameDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync(cancellationToken);

            return categoryNames;
        }
    }
}
