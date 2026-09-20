using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CancelLeaveRecordRequest
{
    public class CancelLeaveRecordRequestCommandHandler : ICommandHandler<CancelLeaveRecordRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CancelLeaveRecordRequestCommandHandler> _logger;

        public CancelLeaveRecordRequestCommandHandler(IRequestService requestService, ILogger<CancelLeaveRecordRequestCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CancelLeaveRecordRequestCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.Repository<Request>()
                .Query(r => r.Id == request.RequestId)
                .Select(r => new { r.Status, r.RequestedById })
                .FirstOrDefaultAsync(cancellationToken);

            if (existing is null)
            {
                _logger.LogWarning("Request not found for ID: {RequestId}", request.RequestId);
                throw new KeyNotFoundException($"Request not found for ID: {request.RequestId}");
            }

            if (existing.RequestedById != request.EmployeeId)
            {
                _logger.LogWarning("Employee {EmployeeId} tried to cancel request {RequestId} owned by {OwnerId}", request.EmployeeId, request.RequestId, existing.RequestedById);
                throw new InvalidOperationException("You can only cancel your own leave requests.");
            }

            if (existing.Status != RequestStatus.InProgress)
            {
                _logger.LogWarning("Request {RequestId} has status {Status} and cannot be cancelled.", request.RequestId, existing.Status);
                throw new InvalidOperationException("Only pending leave requests can be cancelled.");
            }

            return await _requestService.CancelRequestAsync(request.RequestId, request.EmployeeId, cancellationToken);
        }
    }
}