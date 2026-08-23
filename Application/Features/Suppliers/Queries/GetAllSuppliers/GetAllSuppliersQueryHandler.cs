using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetAllSuppliers
{
    public class GetAllSuppliersQueryHandler : IQueryHandler<GetAllSuppliersQuery, List<SupplierDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllSuppliersQueryHandler> _logger;

        public GetAllSuppliersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllSuppliersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
        {
            var supplierDtos = await _unitOfWork.Repository<Supplier>().Query(s =>
            s.Name.Contains(request.Search ?? string.Empty) ||
            s.PhoneNumber.Contains(request.Search ?? string.Empty) ||
            s.Email.Contains(request.Search ?? string.Empty))
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(s => s.PurchaseOrders)
                .Select(SupplierDto.ToDto)
                .ToListAsync(cancellationToken);

            return supplierDtos;
        }
    }
}
