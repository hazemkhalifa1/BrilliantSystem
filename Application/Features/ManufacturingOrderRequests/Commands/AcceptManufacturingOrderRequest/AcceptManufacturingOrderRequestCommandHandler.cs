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

        public AcceptManufacturingOrderRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<AcceptManufacturingOrderRequestCommandHandler> logger, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(AcceptManufacturingOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // BOMListItems must be eagerly loaded - there are no lazy-loading proxies,
                // so without it the stock loop below silently iterates an empty collection.
                var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                    .Query(m => m.RequestId == request.RequestId)
                    .Include(m => m.BOMList)
                    .ThenInclude(b => b.BOMListItems)
                    .FirstOrDefaultAsync(cancellationToken);

                if (manufacturingOrder is null)
                {
                    _logger.LogError("There is no Manufacturing Order with Request Id {RequestId}", request.RequestId);
                    return false;
                }
                if (manufacturingOrder.Status != ManufacturingOrderStatus.Planned)
                {
                    _logger.LogError("Manufacturing Order with Request Id {RequestId} Is not Planned", request.RequestId);
                    return false;
                }
                manufacturingOrder.Status = ManufacturingOrderStatus.InProduction;

                var productsIds = manufacturingOrder.BOMList.BOMListItems.Select(i => i.ComponentProductId);

                // Query() is tracked - GetAsync() is AsNoTracking, so mutating its
                // results would silently never reach the database.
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
                }

                // RequestService owns the transaction here: it starts and commits its own.
                // Wrapping this handler in a transaction as well makes EF throw
                // "The connection is already in a transaction".
                var accepted = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
                if (!accepted)
                {
                    _logger.LogError("Accepting the request {RequestId} did not succeed.", request.RequestId);
                    return false;
                }

                // Flush anything still pending. Do not treat 0 as failure - the service
                // already saved and committed the order status and stock movement.
                await _unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while accepting manufacturing order request {RequestId}.", request.RequestId);
                return false;
            }
        }
    }
}
