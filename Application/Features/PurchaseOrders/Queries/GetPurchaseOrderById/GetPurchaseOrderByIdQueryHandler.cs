using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetPurchaseOrderById
{
    public class GetPurchaseOrderByIdQueryHandler : IQueryHandler<GetPurchaseOrderByIdQuery, PurchaseOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetPurchaseOrderByIdQueryHandler> _logger;

        public GetPurchaseOrderByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetPurchaseOrderByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PurchaseOrderDto> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var dto = await _unitOfWork.Repository<PurchaseOrder>()
                .Query(m => m.Id == request.Id)
                .Select(PurchaseOrderDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (dto is null)
            {
                _logger.LogError("Purchase Order with id {Id} not found.", request.Id);
                throw new NotFoundException($"Purchase Order with id {request.Id} not found.");
            }

            return dto;
        }
    }
}