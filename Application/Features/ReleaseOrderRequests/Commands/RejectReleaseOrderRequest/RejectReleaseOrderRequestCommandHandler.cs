using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.RejectReleaseOrderRequest
{
    public class RejectReleaseOrderRequestCommandHandler : ICommandHandler<RejectReleaseOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<RejectReleaseOrderRequestCommandHandler> _logger;

        public RejectReleaseOrderRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<RejectReleaseOrderRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(RejectReleaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var releaseOrder = await _unitOfWork.Repository<ReleaseOrder>()
                    .Query(ro => ro.RequestId == request.RequestId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (releaseOrder is null)
                {
                    _logger.LogError("There is no Release Order with Request Id {RequestId}", request.RequestId);
                    throw new KeyNotFoundException($"There is no Release Order with Request Id {request.RequestId}");
                }

                var rejected = await _requestService.RejectRequestAsync(
                    request.RequestId, request.UserId, request.RoleName, cancellationToken);

                if (!rejected)
                {
                    _logger.LogError("Rejecting the request {RequestId} did not succeed.", request.RequestId);
                    throw new InvalidOperationException($"Rejecting the request {request.RequestId} did not succeed.");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while rejecting release order request {RequestId}.", request.RequestId);
                throw;
            }
        }
    }
}