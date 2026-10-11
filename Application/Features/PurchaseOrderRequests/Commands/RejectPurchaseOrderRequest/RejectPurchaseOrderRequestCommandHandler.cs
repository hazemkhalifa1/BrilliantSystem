using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.RejectPurchaseOrderRequest
{
    public class RejectPurchaseOrderRequestCommandHandler : ICommandHandler<RejectPurchaseOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RejectPurchaseOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;

        public RejectPurchaseOrderRequestCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RejectPurchaseOrderRequestCommandHandler> logger,
            IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(RejectPurchaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var purchaseOrder = await _unitOfWork.Repository<PurchaseOrder>()
                    .Query(m => m.RequestId == request.RequestId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (purchaseOrder is null)
                {
                    _logger.LogError("There is no Purchase Order with Request Id {RequestId}", request.RequestId);
                    return false;
                }

                if (purchaseOrder.Status is PurchaseOrderStatus.Completed or PurchaseOrderStatus.Cancelled)
                {
                    _logger.LogError("Purchase Order with Request Id {RequestId} is already {Status}.",
                        request.RequestId, purchaseOrder.Status);
                    return false;
                }

                // RequestService.RejectRequestAsync owns the transaction - opening one here too
                // makes EF reject the nested transaction.
                var rejected = await _requestService.RejectRequestAsync(
                    request.RequestId, request.UserId, request.RoleName, cancellationToken);

                if (!rejected)
                {
                    _logger.LogError("Rejecting the request {RequestId} did not succeed.", request.RequestId);
                    return false;
                }

                purchaseOrder.Status = PurchaseOrderStatus.Cancelled;
                await _unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while rejecting purchase order request {RequestId}.", request.RequestId);
                return false;
            }
        }
    }
}