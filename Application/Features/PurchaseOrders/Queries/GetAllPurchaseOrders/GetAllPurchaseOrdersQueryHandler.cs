using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetAllPurchaseOrders
{
    public class GetAllPurchaseOrdersQueryHandler : IQueryHandler<GetAllPurchaseOrdersQuery, PagedResult<PurchaseOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllPurchaseOrdersQueryHandler> _logger;

        public GetAllPurchaseOrdersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllPurchaseOrdersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<PurchaseOrderDto>> Handle(GetAllPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {
            var search = (request.Search ?? string.Empty).Trim();
            var query = _unitOfWork.Repository<PurchaseOrder>()
                .Query(m => m.Request != null
                            && (m.Request.Status == RequestStatus.Approved
                                || (m.Request.RequestedById == request.EmployeeId && m.Request.Status != RequestStatus.Approved))
                            && m.Supplier.Name.Contains(search))
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var orders = await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(PurchaseOrderDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<PurchaseOrderDto>
            {
                Items = orders,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}