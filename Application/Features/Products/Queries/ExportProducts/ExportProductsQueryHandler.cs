using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Queries.ExportProducts
{
    public record ExportProductsQuery : IQuery<List<ProductDto>>
    {
        public Guid? BrandId { get; set; }
        public Guid? SectorId { get; set; }
        public string? Search { get; set; }
        public string? ProductType { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
        public bool CanViewPrice { get; set; }
    }

    public class ExportProductsQueryHandler : IQueryHandler<ExportProductsQuery, List<ProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExportProductsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProductDto>> Handle(ExportProductsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Product>().Query();

            // Same filtering / ordering contract as the on-screen list (GetProductsQueryHandler).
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

            if (!string.IsNullOrWhiteSpace(request.ProductType)
                && Enum.TryParse<ProductType>(request.ProductType.Trim(), ignoreCase: true, out var productType)
                && Enum.IsDefined(productType))
            {
                query = query.Where(p => p.ProductType == productType);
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

            var sortBy = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant();
            var desc = request.SortDescending;

            IOrderedQueryable<Product> ordered = sortBy switch
            {
                "internalcode" => desc ? query.OrderByDescending(p => p.InternalCode) : query.OrderBy(p => p.InternalCode),
                "externalcode" => desc ? query.OrderByDescending(p => p.ExternalCode) : query.OrderBy(p => p.ExternalCode),
                "brand" => desc ? query.OrderByDescending(p => p.Brand.Name) : query.OrderBy(p => p.Brand.Name),
                "type" => desc ? query.OrderByDescending(p => p.ProductType) : query.OrderBy(p => p.ProductType),
                "purchaseprice" => desc ? query.OrderByDescending(p => p.PurchasePrice) : query.OrderBy(p => p.PurchasePrice),
                "sellingprice" => desc ? query.OrderByDescending(p => p.SellingPrice) : query.OrderBy(p => p.SellingPrice),
                "stock" => desc
                    ? query.OrderByDescending(p => p.ProductWarehouses.Sum(pw => pw.Stock))
                    : query.OrderBy(p => p.ProductWarehouses.Sum(pw => pw.Stock)),
                _ => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
            };

            // Keep the same stable tie-breaker so export order matches the table.
            ordered = ordered.ThenBy(p => p.Id);

            var products = await ordered
                .AsNoTracking()
                .Select(ProductDto.MapToResponse)
                .ToListAsync(cancellationToken);

            if (!request.CanViewPrice)
            {
                foreach (var product in products)
                {
                    product.PurchasePrice = 0;
                    product.SellingPrice = 0;
                }
            }

            return products;
        }
    }
}
