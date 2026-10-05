using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Interfaces;
using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.UpdateAddOrderItems
{
    public class UpdateAddOrderItemsCommandHandler : ICommandHandler<UpdateAddOrderItemsCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateAddOrderItemsCommandHandler> _logger;

        public UpdateAddOrderItemsCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateAddOrderItemsCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateAddOrderItemsCommand request, CancellationToken cancellationToken)
        {
            var addOrder = await _unitOfWork.Repository<AddOrder>()
                .Query(a => a.RequestId == request.RequestId)
                .Include(a => a.OrderItems)
                .FirstOrDefaultAsync(cancellationToken);

            if (addOrder is null)
            {
                _logger.LogError("AddOrder not found for RequestId {RequestId}", request.RequestId);
                throw new NotFoundException($"AddOrder for request {request.RequestId} not found");
            }

            foreach (var itm in request.Items)
            {
                var orderItem = addOrder.OrderItems.FirstOrDefault(oi => oi.Id == itm.OrderItemId);
                if (orderItem is null)
                {
                    _logger.LogWarning("OrderItem {OrderItemId} not found in AddOrder {AddOrderId}", itm.OrderItemId, addOrder.Id);
                    continue;
                }

                orderItem.Price = itm.NewPrice;
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
