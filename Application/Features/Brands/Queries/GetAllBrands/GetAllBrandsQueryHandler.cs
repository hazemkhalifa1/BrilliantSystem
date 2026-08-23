using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetAllBrands
{
    public class GetAllBrandsQueryHandler : IQueryHandler<GetAllBrandsQuery, IReadOnlyList<BrandDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBrandsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            var brandDtos = await _unitOfWork.Repository<Brand>()
                .Query(b => b.Name.Contains(request.Search ?? string.Empty))
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(BrandDto.FromEntity)
                .ToListAsync(cancellationToken);

            return brandDtos;
        }
    }
}
