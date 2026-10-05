using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Queries;

    public sealed class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, PagedResult<ProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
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

            var totalCount = await query.CountAsync(cancellationToken);

            var products = await query
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(p => p.ProductWarehouses)
                .Include(p => p.Brand)
                .Select(ProductDto.MapToResponse)
                .ToListAsync(cancellationToken);

            if (!request.CanViewPrice)
            {
                foreach (var product in products)
                    product.Price = 0;
            }

            return new PagedResult<ProductDto>
            {
                Items = products,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
