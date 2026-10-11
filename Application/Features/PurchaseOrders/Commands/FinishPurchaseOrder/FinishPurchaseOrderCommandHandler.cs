using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Commands.FinishPurchaseOrder
{
    public class FinishPurchaseOrderCommandHandler : ICommandHandler<FinishPurchaseOrderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FinishPurchaseOrderCommandHandler> _logger;
        private readonly IRequestService _requestService;

        public FinishPurchaseOrderCommandHandler(IUnitOfWork unitOfWork, ILogger<FinishPurchaseOrderCommandHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(FinishPurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var purchaseOrder = await _unitOfWork.Repository<PurchaseOrder>()
                    .Query(m => m.Id == request.PurchaseOrderId)
                    .Include(m => m.Supplier)
                    .Include(m => m.OrderItems)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(cancellationToken);

                if (purchaseOrder is null)
                {
                    _logger.LogError("There is no Purchase Order with Id {Id}", request.PurchaseOrderId);
                    throw new KeyNotFoundException($"There is no Purchase Order with Id {request.PurchaseOrderId}");
                }

                if (purchaseOrder.Status != PurchaseOrderStatus.InProgress)
                {
                    _logger.LogError("Purchase Order {Id} is {Status}; only an in-progress order can be finished.",
                        request.PurchaseOrderId, purchaseOrder.Status);
                    throw new InvalidOperationException($"Purchase Order {request.PurchaseOrderId} is {purchaseOrder.Status}; only an in-progress order can be finished.");
                }

                purchaseOrder.Status = PurchaseOrderStatus.Completed;

                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.AddOrderRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError("There is no Workflow with Request Type {Type}", RequestType.AddOrderRequest.ToString());
                    throw new KeyNotFoundException($"There is no Workflow with Request Type {RequestType.AddOrderRequest.ToString()}");
                }

                var employeeId = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.ApplicationUserId == request.UserId)
                    .Select(e => e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (employeeId == Guid.Empty)
                {
                    _logger.LogError("user {UserId} is not linked to an Employee record.", request.UserId);
                    throw new InvalidOperationException($"user {request.UserId} is not linked to an Employee record.");
                }

                var description = $"Purchase Order With Number {purchaseOrder.PurchaseOrderNum} Request To Add {purchaseOrder.OrderItems.Count} Item(s) From {purchaseOrder.Supplier?.Name ?? "Supplier"}.";
                var addOrderRequestId = await _requestService.AddRequestAsync(employeeId,
                                                                              workflow.Id,
                                                                              RequestType.AddOrderRequest,
                                                                              description,
                                                                              cancellationToken);

                var addOrder = new AddOrder
                {
                    SupplierId = purchaseOrder.SupplierId,
                    ArrivedDate = purchaseOrder.ArrivedDate,
                    RequestId = addOrderRequestId,
                    OrderItems = purchaseOrder.OrderItems.Select(item => new AddOrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        // The warehouse is intentionally left unset - the reviewing
                        // user decides it per item before accepting the Add Order.
                        WarehouseId = null
                    }).ToList()
                };

                await _unitOfWork.Repository<AddOrder>().AddAsync(addOrder, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);
                if (result <= 0)
                {
                    _logger.LogError("Finishing the Purchase Order is not completed");
                    throw new InvalidOperationException("Finishing the Purchase Order is not completed");
                }

                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while finishing purchase order {Id}.", request.PurchaseOrderId);
                throw;
            }
        }
    }
}