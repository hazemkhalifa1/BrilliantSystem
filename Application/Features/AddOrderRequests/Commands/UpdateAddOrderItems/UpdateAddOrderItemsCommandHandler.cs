using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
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
                .Query(a => a.Id == request.Id)
                .Include(a => a.OrderItems)
                .FirstOrDefaultAsync(cancellationToken);

            if (addOrder is null)
            {
                _logger.LogError("AddOrder not found for Id {Id}", request.Id);
                throw new NotFoundException($"AddOrder for Id {request.Id} not found");
            }

            addOrder.ArrivedDate = addOrder.ArrivedDate != request.ArrivedDate ? request.ArrivedDate : addOrder.ArrivedDate;

            var incomingIds = request.AddOrderItemDtos.Select(r => r.OrderItemId);

            var toRemove = addOrder.OrderItems
                .Where(d => !incomingIds.Contains(d.Id))
                .ToList();

            foreach (var item in toRemove)
            {
                addOrder.OrderItems.Remove(item);
            }

            foreach (var itm in request.AddOrderItemDtos)
            {
                var orderItem = addOrder.OrderItems.FirstOrDefault(oi => oi.Id == itm.OrderItemId);
                if (orderItem is null)
                {
                    var newOrderItem = new AddOrderItem
                    {
                        Id = itm.OrderItemId,
                        ProductId = itm.ProductId,
                        WarehouseId = itm.WarehouseId,
                        Quantity = itm.Quantity,
                        Price = itm.Price ?? 0m,
                        NewPrice = itm.NewPrice ?? 0m
                    };
                    addOrder.OrderItems.Add(newOrderItem);
                }
                else
                {
                    orderItem.Price = orderItem.Price != itm.Price ? itm.Price : orderItem.Price;
                    orderItem.NewPrice = orderItem.NewPrice != itm.NewPrice ? itm.NewPrice : orderItem.NewPrice;
                    orderItem.ProductId = orderItem.ProductId != itm.ProductId ? itm.ProductId : orderItem.ProductId;
                    orderItem.WarehouseId = orderItem.WarehouseId != itm.WarehouseId ? itm.WarehouseId : orderItem.WarehouseId;
                    orderItem.Quantity = orderItem.Quantity != itm.Quantity ? itm.Quantity : orderItem.Quantity;
                }
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
