using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Commands.FinishManufacturingOrder
{
    public class FinishManufacturingOrderCommandHandler : ICommandHandler<FinishManufacturingOrderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FinishManufacturingOrderCommandHandler> _logger;
        private readonly IRequestService _requestService;

        public FinishManufacturingOrderCommandHandler(IUnitOfWork unitOfWork, ILogger<FinishManufacturingOrderCommandHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(FinishManufacturingOrderCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                                    .Query(m => m.Id == request.ManufacturingOrderId)
                                    .Include(m => m.BOMList)
                                        .ThenInclude(b => b.BOMListItems)
                                        .ThenInclude(i => i.ComponentProduct)
                                    .FirstOrDefaultAsync(cancellationToken);

                if (manufacturingOrder is null)
                {
                    _logger.LogError("There is no Manufacturing Order with Id {RequestId}", request.ManufacturingOrderId);
                    throw new KeyNotFoundException($"There is no Manufacturing Order with Id {request.ManufacturingOrderId}");
                }

                if (manufacturingOrder.Status != ManufacturingOrderStatus.InProduction)
                {
                    _logger.LogError("Manufacturing Order {Id} is {Status}; only an in-production order can be finished.",
                        request.ManufacturingOrderId, manufacturingOrder.Status);
                    throw new InvalidOperationException($"Manufacturing Order {request.ManufacturingOrderId} is {manufacturingOrder.Status}; only an in-production order can be finished.");
                }

                manufacturingOrder.Status = ManufacturingOrderStatus.Completed;

                var warehouse = await _unitOfWork.Repository<Warehouse>().ExistsAsync(w => w.Id == request.WareHouseId, cancellationToken);
                if (!warehouse)
                {
                    _logger.LogError("There is no Warehouse with Id {WareHouseId}", request.WareHouseId);
                    throw new KeyNotFoundException($"There is no Warehouse with Id {request.WareHouseId}");
                }

                var finalProduct = await _unitOfWork.Repository<Product>().ExistsAsync(p => p.Id == manufacturingOrder.BOMList.FinalProductId);
                if (!finalProduct)
                {
                    _logger.LogError("There is no Product Order with Request Id {Id}", manufacturingOrder.BOMList.FinalProductId);
                    throw new KeyNotFoundException($"There is no Product Order with Request Id {manufacturingOrder.BOMList.FinalProductId}");
                }

                var addOrder = new AddOrder();

                var FinalProduct = await _unitOfWork.Repository<Product>().GetByIdAsync(manufacturingOrder.BOMList.FinalProductId);
                if (FinalProduct is null)
                {
                    _logger.LogError("There is no Product with Id {Id}", manufacturingOrder.BOMList.FinalProductId);
                    throw new KeyNotFoundException($"There is no Product with Id {manufacturingOrder.BOMList.FinalProductId}");
                }

                var orderItem = new AddOrderItem
                {
                    Quantity = manufacturingOrder.Quantity,
                    ProductId = manufacturingOrder.BOMList.FinalProductId,
                    WarehouseId = request.WareHouseId,
                    Price = manufacturingOrder.BOMList.BOMListItems.Sum(i => i.Quantity * i.ComponentProduct.PurchasePrice)
                };

                addOrder.OrderItems = new List<AddOrderItem> { orderItem };

                var workflow = await _unitOfWork.Repository<Workflow>().Query(w => w.RequestType == RequestType.AddOrderRequest).FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError($"There is no Workflow with Request Type {RequestType.AddOrderRequest.ToString()}");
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

                var addOrderRequestId = await _requestService.AddRequestAsync(employeeId,
                                                                              workflow.Id,
                                                                              RequestType.AddOrderRequest,
                                                                              $"Manufacturing Order With Number {manufacturingOrder.ManufacturingOrderNum} Request To Add Count : {manufacturingOrder.Quantity} Of {FinalProduct.Name} ",
                                                                              cancellationToken);

                addOrder.RequestId = addOrderRequestId;

                await _unitOfWork.Repository<AddOrder>().AddAsync(addOrder, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Accepting Request is not completed");
                    throw new InvalidOperationException("Accepting Request is not completed");
                }

                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex.Message, ex);
                throw;
            }
        }
    }
}
