using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehouseNames
{
    public class GetWarehouseNamesQueryHandler : IQueryHandler<GetWarehouseNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWarehouseNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetWarehouseNamesQuery request, CancellationToken cancellationToken)
        {
            var ListWarehouseNames = await _unitOfWork.Repository<Warehouse>().Query().Select(w => new ItemNameDto
            {
                Id = w.Id,
                Name = w.Name
            }).ToListAsync(cancellationToken);
            return ListWarehouseNames;
        }
    }
}
