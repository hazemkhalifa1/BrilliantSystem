using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAllAddOrders
{
    public class GetAllAddOrdersQueryHandler : IQueryHandler<GetAllAddOrdersQuery, PagedResult<AddOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllAddOrdersQueryHandler> _logger;

        public GetAllAddOrdersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllAddOrdersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<AddOrderDto>> Handle(GetAllAddOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<AddOrder>()
                                             .Query(ao => ao.Request != null
                                                          && ((ao.Request.Status == RequestStatus.Approved) || (ao.Request.RequestedById == request.EmployeeId && ao.Request.Status != RequestStatus.Approved))
                                                          && ao.OrderItems.Any(oi => oi.Product.Name.Contains(request.Search ?? string.Empty)));

            var items = await query
                .OrderByDescending(ao => ao.ArrivedDate)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(AddOrderDto.ToDto)
                .ToListAsync(cancellationToken);

            var totalCount = await query.CountAsync(cancellationToken);

            return new PagedResult<AddOrderDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
