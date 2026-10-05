using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetAllManufacturingOrders
{
    public class GetAllManufacturingOrdersQueryHandler : IQueryHandler<GetAllManufacturingOrdersQuery, PagedResult<ManufacturingOrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllManufacturingOrdersQueryHandler> _logger;

        public GetAllManufacturingOrdersQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllManufacturingOrdersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<ManufacturingOrderDto>> Handle(GetAllManufacturingOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<ManufacturingOrder>()
                .Query(m => m.Request != null && ((m.Request.Status == RequestStatus.Approved) || (m.Request.RequestedById == request.EmployeeId && m.Request.Status != RequestStatus.Approved)) && m.BOMList.FinalProduct.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var orders = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ManufacturingOrderDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<ManufacturingOrderDto>
            {
                Items = orders,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}