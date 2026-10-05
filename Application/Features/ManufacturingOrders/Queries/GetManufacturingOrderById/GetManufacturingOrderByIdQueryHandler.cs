using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetManufacturingOrderById
{
    public class GetManufacturingOrderByIdQueryHandler : IQueryHandler<GetManufacturingOrderByIdQuery, ManufacturingOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetManufacturingOrderByIdQueryHandler> _logger;

        public GetManufacturingOrderByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetManufacturingOrderByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ManufacturingOrderDto> Handle(GetManufacturingOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(m => m.Id == request.Id)
                .Select(ManufacturingOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            if (order is null)
            {
                _logger.LogError("ManufacturingOrder With Id {Id} Not Found", request.Id);
                throw new NotFoundException("ManufacturingOrder is not found");
            }

            return order;
        }
    }
}