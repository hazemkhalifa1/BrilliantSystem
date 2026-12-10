using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Queries;

public sealed class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, PagedResult<ProductIndexDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<ProductIndexDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Product>().Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(search)
                || p.ExternalCode.Contains(search)
                || p.InternalCode.Contains(search));
        }

        if (request.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == request.BrandId.Value);
        }

        if (request.CategoryId.HasValue)
        {
            if (request.IncludeSubCategories)
            {
                // expand the category to itself + every descendant (any depth)
                var categories = await _unitOfWork.Repository<ProductCategory>()
                    .Query()
                    .Select(c => new { c.Id, c.ParentCategoryId })
                    .ToListAsync(cancellationToken);
                var childrenOf = categories
                    .Where(c => c.ParentCategoryId.HasValue)
                    .GroupBy(c => c.ParentCategoryId.Value)
                    .ToDictionary(g => g.Key, g => g.Select(c => c.Id).ToList());

                var ids = new HashSet<Guid> { request.CategoryId.Value };
                var queue = new Queue<Guid>();
                queue.Enqueue(request.CategoryId.Value);
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    if (!childrenOf.TryGetValue(current, out var kids)) continue;
                    foreach (var kid in kids)
                        if (ids.Add(kid))
                            queue.Enqueue(kid);
                }

                query = query.Where(p => p.CategoryId != null && ids.Contains(p.CategoryId.Value));
            }
            else
            {
                query = query.Where(p => p.CategoryId == request.CategoryId.Value);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.ProductType)
            && Enum.TryParse<ProductType>(request.ProductType.Trim(), ignoreCase: true, out var productType)
            && Enum.IsDefined(productType))
        {
            query = query.Where(p => p.ProductType == productType);
        }

        if (request.SectorId.HasValue && request.SectorId.Value != Guid.Empty)
        {
            // sector lives on the category: match the selected sector plus all
            // of its descendant sectors (any depth), through the product category.
            var sectors = await _unitOfWork.Repository<Sector>()
                .Query()
                .Select(s => new { s.Id, s.ParentSectorId })
                .ToListAsync(cancellationToken);
            var sectorChildrenOf = sectors
                .Where(s => s.ParentSectorId.HasValue)
                .GroupBy(s => s.ParentSectorId!.Value)
                .ToDictionary(g => g.Key, g => g.Select(s => s.Id).ToList());

            var sectorIds = new HashSet<Guid> { request.SectorId.Value };
            var sectorQueue = new Queue<Guid>();
            sectorQueue.Enqueue(request.SectorId.Value);
            while (sectorQueue.Count > 0)
            {
                var current = sectorQueue.Dequeue();
                if (!sectorChildrenOf.TryGetValue(current, out var kids)) continue;
                foreach (var kid in kids)
                    if (sectorIds.Add(kid))
                        sectorQueue.Enqueue(kid);
            }

            query = query.Where(p => p.CategoryId != null
                                     && p.Category != null
                                     && p.Category.Sectors.Any(s => sectorIds.Contains(s.Id)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var sortBy = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant();
        var desc = request.SortDescending;

        IOrderedQueryable<Product> ordered = sortBy switch
        {
            "internalcode" => desc ? query.OrderByDescending(p => p.InternalCode) : query.OrderBy(p => p.InternalCode),
            "externalcode" => desc ? query.OrderByDescending(p => p.ExternalCode) : query.OrderBy(p => p.ExternalCode),
            "brand" => desc ? query.OrderByDescending(p => p.Brand.Name) : query.OrderBy(p => p.Brand.Name),
            "category" => desc ? query.OrderByDescending(p => p.Category.Name) : query.OrderBy(p => p.Category.Name),
            "type" => desc ? query.OrderByDescending(p => p.ProductType) : query.OrderBy(p => p.ProductType),
            "purchaseprice" => desc ? query.OrderByDescending(p => p.PurchasePrice) : query.OrderBy(p => p.PurchasePrice),
            "sellingprice" => desc ? query.OrderByDescending(p => p.SellingPrice) : query.OrderBy(p => p.SellingPrice),
            "stock" => desc
                ? query.OrderByDescending(p => p.ProductWarehouses.Sum(pw => pw.Stock))
                : query.OrderBy(p => p.ProductWarehouses.Sum(pw => pw.Stock)),
            _ => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        // stable tie-breaker so paging never repeats or skips rows
        ordered = ordered.ThenBy(p => p.Id);

        var products = await ordered
            .AsNoTracking()
            .Include(p => p.ProductWarehouses)
            .Include(p => p.Brand)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ProductIndexDto.MapToResponse)
            .ToListAsync(cancellationToken);

        if (!request.CanViewPrice)
        {
            foreach (var product in products)
            {
                product.PurchasePrice = 0;
                product.SellingPrice = 0;
            }
        }

        return new PagedResult<ProductIndexDto>
        {
            Items = products,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
