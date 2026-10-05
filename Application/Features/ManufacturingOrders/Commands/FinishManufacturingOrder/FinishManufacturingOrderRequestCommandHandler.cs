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
            using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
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
                    return false;
                }

                if (manufacturingOrder.Status != ManufacturingOrderStatus.InProduction)
                {
                    _logger.LogError("Manufacturing Order {Id} is {Status}; only an in-production order can be finished.",
                        request.ManufacturingOrderId, manufacturingOrder.Status);
                    return false;
                }

                manufacturingOrder.Status = ManufacturingOrderStatus.Completed;

                var warehouse = await _unitOfWork.Repository<Warehouse>().ExistsAsync(w => w.Id == request.WareHouseId, cancellationToken);
                if (!warehouse)
                {
                    _logger.LogError("There is no Warehouse with Id {WareHouseId}", request.WareHouseId);
                    return false;
                }

                var finalProduct = await _unitOfWork.Repository<Product>().ExistsAsync(p => p.Id == manufacturingOrder.BOMList.FinalProductId);
                if (!finalProduct)
                {
                    _logger.LogError("There is no Product Order with Request Id {Id}", manufacturingOrder.BOMList.FinalProductId);
                    return false;
                }

                var addOrder = new AddOrder();

                var orderItem = new AddOrderItem
                {
                    Quantity = manufacturingOrder.Quantity,
                    ProductId = manufacturingOrder.BOMList.FinalProductId,
                    WarehouseId = request.WareHouseId,
                    Price = manufacturingOrder.BOMList.BOMListItems.Sum(i => i.Quantity * i.ComponentProduct.Price)
                };

                addOrder.OrderItems = new List<AddOrderItem> { orderItem };

                var workflow = await _unitOfWork.Repository<Workflow>().Query(w => w.RequestType == RequestType.AddOrderRequest).FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError($"There is no Workflow with Request Type {RequestType.AddOrderRequest.ToString()}");
                    return false;
                }

                var employeeId = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.ApplicationUserId == request.UserId)
                    .Select(e => e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (employeeId == Guid.Empty)
                {
                    _logger.LogError("user {UserId} is not linked to an Employee record.", request.UserId);
                    return false;
                }

                // The add-order has to point back at the request that authorised it,
                // otherwise it is invisible to the approval workflow.
                var addOrderRequestId = await _requestService.AddRequestAsync(employeeId, workflow.Id, RequestType.AddOrderRequest, cancellationToken);
                addOrder.RequestId = addOrderRequestId;

                await _unitOfWork.Repository<AddOrder>().AddAsync(addOrder, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Accepting Request is not completed");
                    return false;
                }

                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex.Message, ex);
                return false;
            }
        }
    }
}
