using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetAllReleaseOrders
{
    public class GetAllReleaseOrdersQueryHandler : IQueryHandler<GetAllReleaseOrdersQuery, PagedResult<ReleaseOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllReleaseOrdersQueryHandler> _logger;

        public GetAllReleaseOrdersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllReleaseOrdersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<ReleaseOrderDto>> Handle(GetAllReleaseOrdersQuery request, CancellationToken cancellationToken)
        {
            var search = request.Search?.Trim();
            var hasSearch = !string.IsNullOrWhiteSpace(search);

            var query = _unitOfWork.Repository<ReleaseOrder>()
                .Query(ro => ro.Request != null
                             && ((ro.Request.Status == BrilliantSystem.Domain.Enums.RequestStatus.Approved)
                                 || (ro.Request.RequestedById == request.EmployeeId && ro.Request.Status != BrilliantSystem.Domain.Enums.RequestStatus.Approved))
                             && ro.OrderItems.Any(oi => oi.Product != null)
                             && (!hasSearch
                                 || ro.OrderItems.Any(oi => oi.Product.Name.Contains(search!))
                                 || ro.Project.Customer.Name.Contains(search!)
                                 || ro.Project.Name.Contains(search!)
                                 ));

            var items = await query
                .OrderByDescending(ro => ro.ReleaseDate)
                .ThenByDescending(ro => ro.Request.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ReleaseOrderDto.ToDto)
                .ToListAsync(cancellationToken);

            var totalCount = await query.CountAsync(cancellationToken);

            return new PagedResult<ReleaseOrderDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}