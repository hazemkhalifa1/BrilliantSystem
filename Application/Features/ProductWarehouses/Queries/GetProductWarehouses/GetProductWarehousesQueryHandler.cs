using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Queries.GetProductWarehouses
{
    public class GetProductWarehousesQueryHandler : IQueryHandler<GetProductWarehousesQuery, PagedResult<ProductWarehouseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductWarehousesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ProductWarehouseDto>> Handle(GetProductWarehousesQuery request, CancellationToken cancellationToken)
        {
            Guid searchGuid = Guid.TryParse(request.Search, out var parsed) ? parsed : Guid.Empty;

            var query = _unitOfWork.Repository<ProductWarehouse>()
                .Query(p => (p.Product.Name.Contains(request.Search ?? string.Empty))
                         || p.Warehouse.Name.Contains(request.Search ?? string.Empty)
                         || (searchGuid != Guid.Empty && p.ProductId == searchGuid)
                         || (searchGuid != Guid.Empty && p.WarehouseId == searchGuid));

            var totalCount = await query.CountAsync(cancellationToken);

            var productWarehouses = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(p => p.Product).Include(p => p.Warehouse)
                .Select(ProductWarehouseDto.ToDto)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return new PagedResult<ProductWarehouseDto>
            {
                Items = productWarehouses,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
