using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CancelPurchaseOrderRequest
{
    public class CancelPurchaseOrderRequestCommandHandler : ICommandHandler<CancelPurchaseOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<CancelPurchaseOrderRequestCommandHandler> _logger;

        public CancelPurchaseOrderRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<CancelPurchaseOrderRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(CancelPurchaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _unitOfWork.Repository<PurchaseOrder>()
                    .Query(m => m.Id == request.PurchaseOrderId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (order is null)
                {
                    _logger.LogError("Purchase Order with Id {PurchaseOrderId} not found.", request.PurchaseOrderId);
                    return false;
                }

                if (order.Status is PurchaseOrderStatus.Completed or PurchaseOrderStatus.Cancelled)
                {
                    _logger.LogError("Purchase Order {Id} is already {Status} and cannot be cancelled.",
                        request.PurchaseOrderId, order.Status);
                    return false;
                }

                var EmployeeId = await _unitOfWork.Repository<Employee>()
                    .Query(m => m.ApplicationUserId == request.UserId)
                    .Select(m => m.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (EmployeeId == Guid.Empty)
                {
                    _logger.LogError("Employee with ApplicationUserId {UserId} not found.", request.UserId);
                    return false;
                }

                // RequestService.CancelRequestAsync owns the transaction - opening one here too
                // makes EF reject the nested transaction.
                var cancelled = await _requestService.CancelRequestAsync(order.RequestId!.Value, EmployeeId, cancellationToken);
                if (!cancelled)
                {
                    _logger.LogError("Could not cancel the workflow step for purchase order {Id}.", request.PurchaseOrderId);
                    return false;
                }

                order.Status = PurchaseOrderStatus.Cancelled;
                await _unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cancelling purchase order {Id}.", request.PurchaseOrderId);
                return false;
            }
        }
    }
}