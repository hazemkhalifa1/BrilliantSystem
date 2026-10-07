using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CancelAddOrder
{
    public class CancelAddOrderCommandHandler : ICommandHandler<CancelAddOrderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<CancelAddOrderCommandHandler> _logger;

        public CancelAddOrderCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<CancelAddOrderCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(CancelAddOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var addOrder = await _unitOfWork.Repository<AddOrder>()
                    .Query(a => a.Id == request.AddOrderId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (addOrder is null)
                {
                    _logger.LogError("AddOrder with Id {AddOrderId} not found.", request.AddOrderId);
                    return false;
                }

                var employeeId = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.ApplicationUserId == request.UserId)
                    .Select(e => e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (employeeId == Guid.Empty)
                {
                    _logger.LogError("Employee with ApplicationUserId {UserId} not found.", request.UserId);
                    return false;
                }

                // RequestService.CancelRequestAsync owns the transaction - opening one
                // here too makes EF reject the nested transaction.
                var cancelled = await _requestService.CancelRequestAsync(addOrder.RequestId, employeeId, cancellationToken);
                if (!cancelled)
                {
                    _logger.LogError("Could not cancel the workflow step for add order {AddOrderId}.", request.AddOrderId);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cancelling add order {AddOrderId}.", request.AddOrderId);
                return false;
            }
        }
    }
}