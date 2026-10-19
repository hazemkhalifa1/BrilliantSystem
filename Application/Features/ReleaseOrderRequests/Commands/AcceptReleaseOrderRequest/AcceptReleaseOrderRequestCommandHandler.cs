using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.AcceptReleaseOrderRequest
{
    public class AcceptReleaseOrderRequestCommandHandler : ICommandHandler<AcceptReleaseOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AcceptReleaseOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;
        private readonly ISequenceService _sequenceService;

        public AcceptReleaseOrderRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<AcceptReleaseOrderRequestCommandHandler> logger, IRequestService requestService, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(AcceptReleaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            // Until the workflow's final step is approved, only advance the request;
            // stock is not released and no journal entry is posted yet.
            if (!await _requestService.IsCurrentStepFinalAsync(request.RequestId, cancellationToken))
            {
                return await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var requestEntity = await _unitOfWork.Repository<Request>()
                    .Query(r => r.Id == request.RequestId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (requestEntity == null)
                {
                    _logger.LogError("Request not found for RequestId: {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"Request not found for RequestId: {request.RequestId}");
                }

                var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                    .Query(ro => ro.RequestId == request.RequestId)
                    .Include(ro => ro.OrderItems)
                    .Include(ro => ro.Project)
                    .FirstOrDefaultAsync(cancellationToken);

                if (releaseOrder == null)
                {
                    _logger.LogError("ReleaseOrder not found for RequestId: {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"ReleaseOrder not found for RequestId: {request.RequestId}");
                }

                var productIds = releaseOrder.OrderItems.Select(i => i.ProductId).Distinct().ToList();
                var warehouseIds = releaseOrder.OrderItems.Select(i => i.WarehouseId).Distinct().ToList();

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
                foreach (var item in releaseOrder.OrderItems)
                {
                    var requestOI = request.Items.FirstOrDefault(i => i.OrderItemId == item.Id);
                    if (requestOI is null)
                    {
                        _logger.LogError("OrderItem not found for OrderItemId: {OrderItemId}", item.Id);
                        throw new KeyNotFoundException($"OrderItem not found for OrderItemId: {item.Id}");
                    }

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


                    var productTransaction = new InventoryTransactions
                    {
                        ProductId = product.Key,
                        WarehouseId = warehouse.Key,
                        Quantity = item.Quantity,
                        TransactionType = TransactionType.Out
                    };

                    await _unitOfWork.Repository<InventoryTransactions>().AddAsync(productTransaction);

                    var productWarehouse = productWarehouses.FirstOrDefault(pw => pw.ProductId == product.Key && pw.WarehouseId == warehouse.Key);
                    var inStock = productWarehouse?.Stock ?? 0m;
                    if (inStock < item.Quantity)
                    {
                        throw new ConflictException($"Insufficient stock for {product.Value.Name} ({inStock:N0} available).");
                    }

                    if (productWarehouse is not null)
                    {
                        productWarehouse.Stock -= item.Quantity;
                        _unitOfWork.Repository<ProductWarehouse>().Update(productWarehouse);
                    }
                }

                releaseOrder.ReleaseOrderNum = await _sequenceService.NextAsync(ISequenceService.ReleaseOrder, cancellationToken);

                var acceptResult = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
                if (!acceptResult)
                {
                    _logger.LogError("Failed to accept ReleaseOrderRequest for RequestId: {RequestId}", request.RequestId);
                    throw new InvalidOperationException("Failed to accept release order request.");
                }

                //var customerAccount = releaseOrder.Customer.AccountId;

                var totalPrice = releaseOrder.OrderItems.Sum(i => i.Quantity * i.Price);

                var jurnalEntry = JournalEntry.Create(DateOnly.FromDateTime(DateTime.UtcNow),
                                                      $"{requestEntity.Description} ,ReleaseOrder {releaseOrder.Id} accepted",
                                                      JournalEntrySource.ReleaseOrder,
                                                      request.UserId,
                                                      releaseOrder.ReleaseOrderNum,
                                                      releaseOrder.RequestId);
                var warehouseAccount = await _unitOfWork.Repository<Account>()
                    .Query(a => a.Id == Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961"))
                    .FirstOrDefaultAsync(cancellationToken);

                if (warehouseAccount == null)
                {
                    _logger.LogError("WarehouseAccount not found for WarehouseId: {WarehouseId}", Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961"));
                    throw new KeyNotFoundException($"WarehouseAccount not found for WarehouseId: {Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961")}");
                }

                var customerWIPAccountId = await _unitOfWork.Repository<Customer>()
                    .Query(c => c.Id == releaseOrder.Project.CustomerId)
                    .Select(c => c.WIPAccountId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (customerWIPAccountId == null)
                {
                    _logger.LogError("Customer not found for CustomerId: {CustomerId}", releaseOrder.Project.CustomerId);
                    throw new KeyNotFoundException($"Customer not found for CustomerId: {releaseOrder.Project.CustomerId}");
                }

                var customerAccount = await _unitOfWork.Repository<Account>()
                                    .Query(ca => ca.Id == customerWIPAccountId)
                                    .FirstOrDefaultAsync(cancellationToken);

                if (customerAccount == null)
                {
                    _logger.LogError("Customer WIP Account not found for AccountId: {AccountId}", customerWIPAccountId);
                    throw new KeyNotFoundException($"Customer WIP Account not found for AccountId: {customerWIPAccountId}");
                }

                jurnalEntry.AddLine(warehouseAccount.Id, 0, totalPrice.Value, "");
                warehouseAccount.TotalCr += totalPrice.Value;

                jurnalEntry.AddLine(Guid.Parse("69AB2CEB-D5A1-4530-A76F-71ACF60F1961"), totalPrice.Value, 0, requestEntity.Description);
                customerAccount.TotalDr += totalPrice.Value;

                await _unitOfWork.Repository<JournalEntry>().AddAsync(jurnalEntry, cancellationToken);

                var updateResult = await _unitOfWork.CompleteAsync(cancellationToken);
                if (updateResult <= 0)
                {
                    _logger.LogError("Failed to update stock for ReleaseOrderRequest with RequestId: {RequestId}", request.RequestId);
                    throw new InvalidOperationException("Failed to update stock.");
                }
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting ReleaseOrderRequest for RequestId: {RequestId}", request.RequestId);
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}