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

            if (request.CategoryId.HasValue && request.CategoryId.Value != Guid.Empty)
            {
                var categories = await _unitOfWork.Repository<ProductCategory>()
                    .Query()
                    .Select(c => new { c.Id, c.ParentCategoryId })
                    .ToListAsync(cancellationToken);

                var childrenOf = categories
                    .Where(c => c.ParentCategoryId.HasValue)
                    .GroupBy(c => c.ParentCategoryId!.Value)
                    .ToDictionary(g => g.Key, g => g.Select(c => c.Id).ToList());

                var ids = CollectDescendants(request.CategoryId.Value, childrenOf);
                query = query.Where(p => p.CategoryId != null && ids.Contains(p.CategoryId.Value));
            }

            if (request.SectorId.HasValue && request.SectorId.Value != Guid.Empty)
            {
                var sectors = await _unitOfWork.Repository<Sector>()
                    .Query()
                    .Select(s => new { s.Id, s.ParentSectorId })
                    .ToListAsync(cancellationToken);

                var sectorChildrenOf = sectors
                    .Where(s => s.ParentSectorId.HasValue)
                    .GroupBy(s => s.ParentSectorId!.Value)
                    .ToDictionary(g => g.Key, g => g.Select(s => s.Id).ToList());

                var sectorIds = CollectDescendants(request.SectorId.Value, sectorChildrenOf);
                query = query.Where(p => p.CategoryId != null
                                         && p.Category != null
                                         && p.Category.Sectors.Any(s => sectorIds.Contains(s.Id)));
            }

            return await query
                .OrderBy(p => p.Name)
                .Select(p => new ProductNameDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Type = p.ProductType,
                    Description = p.Description,
                    SellingPrice = p.SellingPrice,
                    BrandId = p.BrandId,
                    CategoryId = p.CategoryId,
                    SectorIds = p.Category!.Sectors.Select(s => s.Id).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        private static HashSet<Guid> CollectDescendants(Guid rootId, Dictionary<Guid, List<Guid>> childrenOf)
        {
            var ids = new HashSet<Guid> { rootId };
            var queue = new Queue<Guid>();
            queue.Enqueue(rootId);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (!childrenOf.TryGetValue(current, out var kids)) continue;
                foreach (var kid in kids)
                {
                    if (ids.Add(kid))
                        queue.Enqueue(kid);
                }
            }
            return ids;
        }
    }
}
