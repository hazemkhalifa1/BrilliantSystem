using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.AddOrderRequests.Dtos;
using BrilliantSystem.Application.Features.AddOrders.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Queries.GetAddOrderRequest
{
    public class GetAddOrderRequestQueryHandler : IQueryHandler<GetAddOrderRequestQuery, AddOrderRequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAddOrderRequestQueryHandler> _logger;
        private readonly IRequestService _requestService;

        public GetAddOrderRequestQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAddOrderRequestQueryHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<AddOrderRequestDto> Handle(GetAddOrderRequestQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _requestService.GetRequestByIdAsync(request.RequestId, cancellationToken);
            if (requestDto is null)
            {
                _logger.LogError("Can not found Request with id {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found Request with id {request.RequestId}");
            }

            var addOrder = await _unitOfWork.Repository<AddOrder>()
                .Query(a => a.RequestId == request.RequestId)
                .Select(AddOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (addOrder is null)
            {
                _logger.LogError("Can not found AddOrder with RequestId {RequestId}", request.RequestId);
                throw new NotFoundException($"Can not found AddOrder with RequestId {request.RequestId}");
            }

            return new AddOrderRequestDto
            {
                OrderDto = addOrder,
                RequestDto = requestDto
            };
        }
    }
}