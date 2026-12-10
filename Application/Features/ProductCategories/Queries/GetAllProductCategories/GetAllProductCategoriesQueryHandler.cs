using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductCategories.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.ProductCategories.Queries.GetAllProductCategories
{
    public class GetAllProductCategoriesQueryHandler : IQueryHandler<GetAllProductCategoriesQuery, PagedResult<ProductCategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllProductCategoriesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ProductCategoryDto>> Handle(GetAllProductCategoriesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<ProductCategory>().Query();

            if (request.BrandId.HasValue && request.BrandId.Value != Guid.Empty)
            {
                query = query.Where(c => c.BrandId == request.BrandId.Value);
            }

            if (request.SectorId.HasValue && request.SectorId.Value != Guid.Empty)
            {
                query = query.Where(c => c.Sectors.Any(s => s.Id == request.SectorId.Value));
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(c => c.Name.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(c => c.Brand.Name)
                .ThenBy(c => c.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ProductCategoryDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<ProductCategoryDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
