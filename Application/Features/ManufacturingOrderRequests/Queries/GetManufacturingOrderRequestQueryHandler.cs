using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Dtos;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Queries
{
    public class GetManufacturingOrderRequestQueryHandler : IQueryHandler<GetManufacturingOrderRequestQuery, ManufacturingOrderRequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetManufacturingOrderRequestQueryHandler> _logger;
        private readonly IRequestService _requestService;

        public GetManufacturingOrderRequestQueryHandler(IUnitOfWork unitOfWork, ILogger<GetManufacturingOrderRequestQueryHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<ManufacturingOrderRequestDto> Handle(GetManufacturingOrderRequestQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _requestService.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (requestDto is null)
            {
                _logger.LogError("Can not found Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Request with id {request.RequestId}");
            }

            var orderDto = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(m => m.RequestId == request.RequestId)
                .Select(ManufacturingOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (orderDto is null)
            {
                _logger.LogError("Can not found Manufacturing Order Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Manufacturing Order Request with id {request.RequestId}");
            }

            return new ManufacturingOrderRequestDto
            {
                ManufacturingOrderDto = orderDto,
                RequestDto = requestDto
            };
        }
    }
}