using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.AcceptManufacturingOrderRequest
{
    public class AcceptManufacturingOrderRequestCommandHandler : ICommandHandler<AcceptManufacturingOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AcceptManufacturingOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;
        private readonly ISequenceService _sequenceService;

        public AcceptManufacturingOrderRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<AcceptManufacturingOrderRequestCommandHandler> logger, IRequestService requestService, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(AcceptManufacturingOrderRequestCommand request, CancellationToken cancellationToken)
        {
            // Until the workflow's final step is approved, only advance the request;
            // the manufacturing order is not started (and no stock is consumed) yet.
            if (!await _requestService.IsCurrentStepFinalAsync(request.RequestId, cancellationToken))
            {
                return await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                    .Query(m => m.RequestId == request.RequestId)
                    .Include(m => m.BOMList)
                    .ThenInclude(b => b.BOMListItems)
                    .FirstOrDefaultAsync(cancellationToken);

                if (manufacturingOrder is null)
                {
                    _logger.LogError("There is no Manufacturing Order with Request Id {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"Manufacturing Order with Request Id {request.RequestId} not found.");
                }
                if (manufacturingOrder.Status != ManufacturingOrderStatus.Planned)
                {
                    _logger.LogError("Manufacturing Order with Request Id {RequestId} Is not Planned", request.RequestId);
                    throw new Exception($"Manufacturing Order with Request Id {request.RequestId} Is not Planned");
                }
                manufacturingOrder.Status = ManufacturingOrderStatus.InProduction;

                var productsIds = manufacturingOrder.BOMList.BOMListItems.Select(i => i.ComponentProductId);
                var products = await _unitOfWork.Repository<ProductWarehouse>()
                    .Query(p => productsIds.Contains(p.ProductId))
                    .ToListAsync(cancellationToken);

                foreach (var item in manufacturingOrder.BOMList.BOMListItems)
                {
                    var product = products.Where(p => (p.ProductId == item.ComponentProductId) && (p.Stock >= (item.Quantity * manufacturingOrder.Quantity))).FirstOrDefault();
                    if (product is null)
                    {
                        _logger.LogError($"Product with id : {item.ComponentProductId} dosen't have enough stock");
                        throw new Exception($"Product with id : {item.ComponentProductId} dosen't have enough stock");
                    }
                    product.Stock -= (item.Quantity * manufacturingOrder.Quantity);

                    var productTransaction = new InventoryTransactions
                    {
                        ProductId = product.ProductId,
                        WarehouseId = product.WarehouseId,
                        Quantity = item.Quantity * manufacturingOrder.Quantity,
                        TransactionType = TransactionType.Out,
                        Description = $"Out For Manufacturing {manufacturingOrder.Quantity} Of {manufacturingOrder.BOMList.FinalProduct.Name}"
                    };

                    await _unitOfWork.Repository<InventoryTransactions>().AddAsync(productTransaction);
                }

                var accepted = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
                if (!accepted)
                {
                    _logger.LogError("Accepting the request {RequestId} did not succeed.", request.RequestId);
                    throw new Exception($"Accepting the request {request.RequestId} did not succeed.");
                }
                manufacturingOrder.ManufacturingOrderNum = await _sequenceService.NextAsync(ISequenceService.ManufacturingOrder, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while accepting manufacturing order request {RequestId}.", request.RequestId);
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
