using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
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
            // Until the workflow's final step is approved, only advance the request;
            // stock is not received and no journal entry is posted yet.
            if (!await _requestService.IsCurrentStepFinalAsync(request.RequestId, cancellationToken))
            {
                if (request.Items.Count > 0)
                {
                    var pendingOrder = await _unitOfWork.Repository<AddOrder>()
                        .Query(ad => ad.RequestId == request.RequestId)
                        .Include(ad => ad.OrderItems)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (pendingOrder is not null)
                    {
                        var updated = false;
                        foreach (var item in pendingOrder.OrderItems)
                        {
                            var requestOI = request.Items.FirstOrDefault(i => i.OrderItemId == item.Id);
                            if (requestOI?.WarehouseId is { } wid && wid != Guid.Empty && item.WarehouseId != wid)
                            {
                                item.WarehouseId = wid;
                                updated = true;
                            }
                        }

                        if (updated)
                            await _unitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                return await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {

                var addOrder = await _unitOfWork.Repository<AddOrder>().Query(ad => ad.RequestId == request.RequestId).Include(ad => ad.OrderItems).FirstOrDefaultAsync(cancellationToken);
                if (addOrder == null)
                {
                    _logger.LogError("AddOrder not found for RequestId: {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"AddOrder not found for RequestId: {request.RequestId}");
                }

                foreach (var item in addOrder.OrderItems)
                {
                    var requestOI = request.Items.FirstOrDefault(i => i.OrderItemId == item.Id);
                    if (requestOI?.WarehouseId is { } wid && wid != Guid.Empty)
                        item.WarehouseId = wid;
                }

                if (addOrder.OrderItems.Any(oi => (oi.WarehouseId == null) || oi.WarehouseId == Guid.Empty))
                {
                    _logger.LogError("There is lines without Warehouse add it first");
                    throw new ConflictException("There is lines without Warehouse add it first");
                }

                var requestEntity = await _unitOfWork.Repository<Request>().GetByIdAsync(request.RequestId);

                if (requestEntity is null)
                {
                    _logger.LogError("Request not found for RequestId: {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"Request not found for RequestId: {request.RequestId}");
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

                var changed = new List<Guid>();
                foreach (var item in addOrder.OrderItems)
                {
                    var requestOI = request.Items.FirstOrDefault(i => i.OrderItemId == item.Id);
                    if (requestOI is null)
                    {
                        _logger.LogError("OrderItem not found for OrderItemId: {OrderItemId}", item.Id);
                        throw new KeyNotFoundException($"OrderItem not found for OrderItemId: {item.Id}");
                    }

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

                    if (changed.Count > 0 && !request.ConfirmPriceChanges)
                    {
                        throw new ConflictException("Some item prices were changed. Confirm to proceed.");
                    }

                    product.Value.PurchasePrice = requestOI.NewPrice;
                    _unitOfWork.Repository<Product>().Update(product.Value);

                    item.NewPrice = requestOI.NewPrice;

                    var productTransaction = new InventoryTransactions
                    {
                        ProductId = product.Key,
                        WarehouseId = warehouse.Key,
                        Quantity = item.Quantity,
                        TransactionType = TransactionType.In,
                        Description = requestEntity.Description ?? string.Empty
                    };

                    await _unitOfWork.Repository<InventoryTransactions>().AddAsync(productTransaction);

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
                var requestResult = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
                if (!requestResult)
                {
                    _logger.LogError("Failed to accept AddOrderRequest with RequestId: {RequestId}", request.RequestId);
                    throw new InvalidOperationException("Failed to accept AddOrderRequest.");
                }

                var req = await _unitOfWork.Repository<Request>().GetByIdAsync(request.RequestId, cancellationToken);

                var totalPrice = addOrder.OrderItems.Sum(i => i.Quantity * i.NewPrice);

                var jurnalEntry = JournalEntry.Create(DateOnly.FromDateTime(DateTime.UtcNow), $"AddOrder {addOrder.Id} accepted", JournalEntrySource.AddOrder, request.UserId, addOrder.AddOrderNum, addOrder.RequestId);

                jurnalEntry.AddLine(Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961"), 0, totalPrice.Value, req.Description);
                jurnalEntry.AddLine(Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961"), totalPrice.Value, 0, "");

                await _unitOfWork.Repository<JournalEntry>().AddAsync(jurnalEntry, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);
                if (result <= 0)
                {
                    _logger.LogError("Failed to update stock for AddOrderRequest with RequestId: {RequestId}", request.RequestId);
                    throw new InvalidOperationException("Failed to update stock.");
                }


                await transaction.CommitAsync(cancellationToken);

                return result > 0 && requestResult;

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
