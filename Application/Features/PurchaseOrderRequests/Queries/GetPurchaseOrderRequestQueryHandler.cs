using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Dtos;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Queries
{
    public class GetPurchaseOrderRequestQueryHandler : IQueryHandler<GetPurchaseOrderRequestQuery, PurchaseOrderRequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetPurchaseOrderRequestQueryHandler> _logger;
        private readonly IRequestService _requestService;

        public GetPurchaseOrderRequestQueryHandler(IUnitOfWork unitOfWork, ILogger<GetPurchaseOrderRequestQueryHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<PurchaseOrderRequestDto> Handle(GetPurchaseOrderRequestQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _requestService.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (requestDto is null)
            {
                _logger.LogError("Can not found Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Request with id {request.RequestId}");
            }

            var orderDto = await _unitOfWork.Repository<PurchaseOrder>()
                .Query(m => m.RequestId == request.RequestId)
                .Select(PurchaseOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (orderDto is null)
            {
                _logger.LogError("Can not found Purchase Order Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Purchase Order Request with id {request.RequestId}");
            }

            return new PurchaseOrderRequestDto
            {
                PurchaseOrderDto = orderDto,
                RequestDto = requestDto
            };
        }
    }
}