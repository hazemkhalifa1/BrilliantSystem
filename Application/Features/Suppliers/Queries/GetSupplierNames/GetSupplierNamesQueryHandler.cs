using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierNames
{
    public class GetSupplierNamesQueryHandler : IQueryHandler<GetSupplierNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSupplierNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetSupplierNamesQuery request, CancellationToken cancellationToken)
        {
            var ListSupplierNames = await _unitOfWork.Repository<Supplier>().Query(s => s.SupplierType == request.SupplierType).Select(s => new ItemNameDto
            {
                Id = s.Id,
                Name = s.Name
            }).ToListAsync(cancellationToken);
            return ListSupplierNames;
        }
    }
}
