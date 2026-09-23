using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehousesCount
{
    public record GetWarehousesCountQuery : IQuery<int>;
    public class GetWarehousesCountQueryHandler : IQueryHandler<GetWarehousesCountQuery, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWarehousesCountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(GetWarehousesCountQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Repository<Warehouse>().GetCountAsync();
    }
}
