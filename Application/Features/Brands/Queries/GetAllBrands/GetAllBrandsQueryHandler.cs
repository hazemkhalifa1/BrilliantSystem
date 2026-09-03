using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetAllBrands
{
    public class GetAllBrandsQueryHandler : IQueryHandler<GetAllBrandsQuery, PagedResult<BrandDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBrandsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Brand>()
                .Query(b => b.Name.Contains(request.Search ?? string.Empty));

            var totalCount = await query.CountAsync(cancellationToken);

            var brandDtos = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(BrandDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<BrandDto>
            {
                Items = brandDtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
