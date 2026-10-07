using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CancelReleaseOrder
{
    public class CancelReleaseOrderCommandHandler : ICommandHandler<CancelReleaseOrderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<CancelReleaseOrderCommandHandler> _logger;

        public CancelReleaseOrderCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<CancelReleaseOrderCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(CancelReleaseOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                    .Query(ro => ro.Id == request.ReleaseOrderId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (releaseOrder is null)
                {
                    _logger.LogError("ReleaseOrder with Id {ReleaseOrderId} not found.", request.ReleaseOrderId);
                    throw new KeyNotFoundException($"ReleaseOrder with Id {request.ReleaseOrderId} not found.");
                }

                var employeeId = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.ApplicationUserId == request.UserId)
                    .Select(e => e.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (employeeId == Guid.Empty)
                {
                    _logger.LogError("Employee with ApplicationUserId {UserId} not found.", request.UserId);
                    throw new KeyNotFoundException($"Employee with ApplicationUserId {request.UserId} not found.");
                }

                var cancelled = await _requestService.CancelRequestAsync(releaseOrder.RequestId, employeeId, cancellationToken);
                if (!cancelled)
                {
                    _logger.LogError("Could not cancel the workflow step for release order {ReleaseOrderId}.", request.ReleaseOrderId);
                    throw new InvalidOperationException("Failed to cancel the release order.");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while cancelling release order {ReleaseOrderId}.", request.ReleaseOrderId);
                throw;
            }
        }
    }
}