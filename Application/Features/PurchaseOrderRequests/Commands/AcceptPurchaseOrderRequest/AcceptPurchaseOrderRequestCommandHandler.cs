using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.AcceptPurchaseOrderRequest
{
    public class AcceptPurchaseOrderRequestCommandHandler : ICommandHandler<AcceptPurchaseOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AcceptPurchaseOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;
        private readonly ISequenceService _sequenceService;

        public AcceptPurchaseOrderRequestCommandHandler(IUnitOfWork unitOfWork, ILogger<AcceptPurchaseOrderRequestCommandHandler> logger, IRequestService requestService, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(AcceptPurchaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            // Until the workflow's final step is approved, only advance the request;
            // the purchase order is not moved into its active state yet.
            if (!await _requestService.IsCurrentStepFinalAsync(request.RequestId, cancellationToken))
            {
                return await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
            }

            var purchaseOrder = await _unitOfWork.Repository<PurchaseOrder>()
                .Query(m => m.RequestId == request.RequestId)
                .FirstOrDefaultAsync(cancellationToken);

            if (purchaseOrder is null)
            {
                _logger.LogError("There is no Purchase Order with Request Id {RequestId}", request.RequestId);
                throw new KeyNotFoundException($"Purchase Order with Request Id {request.RequestId} not found.");
            }
            if (purchaseOrder.Status != PurchaseOrderStatus.Planned)
            {
                _logger.LogError("Purchase Order with Request Id {RequestId} Is not Planned", request.RequestId);
                throw new Exception($"Purchase Order with Request Id {request.RequestId} Is not Planned");
            }

            // RequestService.AcceptRequestAsync owns the transaction - opening one here too
            // makes EF reject the nested transaction ("already in a transaction").
            var accepted = await _requestService.AcceptRequestAsync(request.RequestId, request.UserId, request.RoleName, request.Comment, cancellationToken);
            if (!accepted)
            {
                _logger.LogError("Accepting the request {RequestId} did not succeed.", request.RequestId);
                throw new Exception($"Accepting the request {request.RequestId} did not succeed.");
            }

            purchaseOrder.Status = PurchaseOrderStatus.InProgress;
            purchaseOrder.PurchaseOrderNum = await _sequenceService.NextAsync(ISequenceService.PurchaseOrder, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}