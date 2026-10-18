using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.UpdateReleaseOrderItems
{
    public class UpdateReleaseOrderItemsCommandHandler : ICommandHandler<UpdateReleaseOrderItemsCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateReleaseOrderItemsCommandHandler> _logger;

        public UpdateReleaseOrderItemsCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateReleaseOrderItemsCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateReleaseOrderItemsCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                .Query(ro => ro.Id == request.Id)
                .Include(ro => ro.OrderItems)
                .FirstOrDefaultAsync(cancellationToken);

                if (releaseOrder is null)
                {
                    _logger.LogError("ReleaseOrder not found for Id {Id}", request.Id);
                    throw new NotFoundException($"ReleaseOrder for Id {request.Id} not found");
                }

                releaseOrder.ReleaseDate = releaseOrder.ReleaseDate != request.ReleaseDate ? request.ReleaseDate : releaseOrder.ReleaseDate;
                releaseOrder.ProjectId = releaseOrder.ProjectId != request.ProjectId ? request.ProjectId : releaseOrder.ProjectId;

                var incomingIds = request.AddOrderItemDtos.Select(r => r.OrderItemId);

                var toRemove = releaseOrder.OrderItems
                    .Where(d => !incomingIds.Contains(d.Id))
                    .ToList();

                foreach (var item in toRemove)
                {
                    releaseOrder.OrderItems.Remove(item);
                }

                foreach (var itm in request.AddOrderItemDtos)
                {
                    var orderItem = releaseOrder.OrderItems.FirstOrDefault(oi => oi.Id == itm.OrderItemId);
                    if (orderItem is null)
                    {
                        var newOrderItem = new ReleaseOrderItem
                        {
                            Id = itm.OrderItemId,
                            ProductId = itm.ProductId,
                            WarehouseId = itm.WarehouseId,
                            Quantity = itm.Quantity,
                            Price = itm.Price
                        };
                        releaseOrder.OrderItems.Add(newOrderItem);
                    }
                    else
                    {
                        orderItem.ProductId = orderItem.ProductId != itm.ProductId ? itm.ProductId : orderItem.ProductId;
                        orderItem.WarehouseId = orderItem.WarehouseId != itm.WarehouseId ? itm.WarehouseId : orderItem.WarehouseId;
                        orderItem.Quantity = orderItem.Quantity != itm.Quantity ? itm.Quantity : orderItem.Quantity;
                        orderItem.Price = orderItem.Price != itm.Price ? itm.Price : orderItem.Price;

                    }
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ReleaseOrderItems for ReleaseOrder Id {Id}", request.Id);
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}