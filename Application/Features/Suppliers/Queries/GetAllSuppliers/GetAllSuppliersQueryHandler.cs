using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetAllSuppliers
{
    public class GetAllSuppliersQueryHandler : IQueryHandler<GetAllSuppliersQuery, PagedResult<SupplierDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllSuppliersQueryHandler> _logger;

        public GetAllSuppliersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllSuppliersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Supplier>().Query(s =>
                s.Name.ToLower().Contains((request.Search ?? string.Empty).ToLower()) ||
                s.PhoneNumber.ToLower().Contains((request.Search ?? string.Empty).ToLower()) ||
                s.Email.ToLower().Contains((request.Search ?? string.Empty).ToLower()));

            var totalCount = await query.CountAsync(cancellationToken);

            var supplierDtos = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(s => s.PurchaseOrders)
                .Select(SupplierDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<SupplierDto>
            {
                Items = supplierDtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
