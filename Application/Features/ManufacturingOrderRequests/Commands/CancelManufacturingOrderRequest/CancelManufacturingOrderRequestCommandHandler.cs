using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CancelManufacturingOrderRequest
{
    public class CancelManufacturingOrderRequestCommandHandler : ICommandHandler<CancelManufacturingOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<CancelManufacturingOrderRequestCommandHandler> _logger;

        public CancelManufacturingOrderRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<CancelManufacturingOrderRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(CancelManufacturingOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _unitOfWork.Repository<ManufacturingOrder>()
                    .Query(m => m.Id == request.ManufactoringOrderId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (order is null)
                {
                    _logger.LogError("Manufacturing Order with Id {ManufactoringOrderId} not found.", request.ManufactoringOrderId);
                    return false;
                }

                if (order.Status is ManufacturingOrderStatus.Completed or ManufacturingOrderStatus.Cancelled)
                {
                    _logger.LogError("Manufacturing Order {Id} is already {Status} and cannot be cancelled.",
                        request.ManufactoringOrderId, order.Status);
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
                var cancelled = await _requestService.CancelRequestAsync(order.RequestId, EmployeeId, cancellationToken);
                if (!cancelled)
                {
                    _logger.LogError("Could not cancel the workflow step for manufacturing order {Id}.", request.ManufactoringOrderId);
                    return false;
                }

                order.Status = ManufacturingOrderStatus.Cancelled;
                await _unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cancelling manufacturing order {Id}.", request.ManufactoringOrderId);
                return false;
            }
        }
    }
}