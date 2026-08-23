using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Warehouses.Queries;

public sealed class GetWarehousesQueryHandler : IQueryHandler<GetWarehousesQuery, IReadOnlyList<WarehouseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetWarehousesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<WarehouseDto>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Warehouse>().Query();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(w => w.Name.Contains(search) || w.Location.Contains(search));
        }

        var warehouses = await query
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(WarehouseDto.MapToResponse)
            .ToListAsync(cancellationToken);

        return warehouses;
    }
}
