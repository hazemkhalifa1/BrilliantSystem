using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.AcceptAddOrderRequest
{
    public class AcceptAddOrderRequestCommandHandler : ICommandHandler<AcceptAddOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AcceptAddOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;

        public AcceptAddOrderRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<AcceptAddOrderRequestCommandHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(AcceptAddOrderRequestCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {

                var addOrder = await _unitOfWork.Repository<AddOrder>().Query(ad => ad.RequestId == request.RequestId).Include(ad => ad.OrderItems).FirstOrDefaultAsync(cancellationToken);
                if (addOrder == null)
                {
                    _logger.LogError("AddOrder not found for RequestId: {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"AddOrder not found for RequestId: {request.RequestId}");
                }

                var productIds = addOrder.OrderItems.Select(i => i.ProductId).Distinct().ToList();
                var warehouseIds = addOrder.OrderItems.Select(i => i.WarehouseId).Distinct().ToList();

                var products = await _unitOfWork.Repository<Product>()
                    .Query(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id, cancellationToken);

                var warehouses = await _unitOfWork.Repository<Warehouse>()
                    .Query(w => warehouseIds.Contains(w.Id))
                    .ToDictionaryAsync(w => w.Id, cancellationToken);

                var productWarehouses = await _unitOfWork.Repository<ProductWarehouse>()
                    .Query(pw => productIds.Contains(pw.ProductId) && warehouseIds.Contains(pw.WarehouseId))
                    .ToListAsync(cancellationToken);

                // Detect price changes compared to stored OrderItem.Price
                var changed = new List<Guid>();
                foreach (var item in addOrder.OrderItems)
                {
                    var requestOI = request.Items.FirstOrDefault(i => i.OrderItemId == item.Id);
                    if (requestOI is null)
                    {
                        _logger.LogError("OrderItem not found for OrderItemId: {OrderItemId}", item.Id);
                        throw new KeyNotFoundException($"OrderItem not found for OrderItemId: {item.Id}");
                    }

                    // if the stored price differs from the requested new price, mark changed
                    var storedPrice = item.Price ?? 0m;
                    if (storedPrice != requestOI.NewPrice)
                        changed.Add(item.Id);

                    var product = products.FirstOrDefault(p => p.Key == item.ProductId);
                    if (product.Value == null)
                    {
                        _logger.LogError("Product not found for ProductId: {ProductId}", item.ProductId);
                        throw new KeyNotFoundException($"Product not found for ProductId: {item.ProductId}");
                    }

                    var warehouse = warehouses.FirstOrDefault(w => w.Key == item.WarehouseId);
                    if (warehouse.Value == null)
                    {
                        _logger.LogError("Warehouse not found for WarehouseId: {WarehouseId}", item.WarehouseId);
                        throw new KeyNotFoundException($"Warehouse not found for WarehouseId: {item.WarehouseId}");
                    }

                    // if there are price changes and the caller did not confirm, throw conflict
                    if (changed.Count > 0 && !request.ConfirmPriceChanges)
                    {
                        throw new BrilliantSystem.Application.Common.Exceptions.ConflictException("Some item prices were changed. Confirm to proceed.");
                    }

                    product.Value.Price = requestOI.NewPrice;
                    _unitOfWork.Repository<Product>().Update(product.Value);

                    item.NewPrice = requestOI.NewPrice;

                    var productWarehouse = productWarehouses.FirstOrDefault(pw => pw.ProductId == product.Key && pw.WarehouseId == warehouse.Key);
                    if (productWarehouse is not null)
                    {
                        productWarehouse.Stock += item.Quantity;
                        _unitOfWork.Repository<ProductWarehouse>().Update(productWarehouse);
                    }
                    else
                    {
                        var ProductWarehouse = new ProductWarehouse
                        {
                            ProductId = product.Key,
                            WarehouseId = warehouse.Key,
                            Stock = item.Quantity
                        };
                        await _unitOfWork.Repository<ProductWarehouse>().AddAsync(ProductWarehouse, cancellationToken);
                    }
                }

                var result = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting AddOrderRequest for RequestId: {RequestId}", request.RequestId);
                await transaction.RollbackAsync(cancellationToken);
                throw;

            }
        }
    }
}
