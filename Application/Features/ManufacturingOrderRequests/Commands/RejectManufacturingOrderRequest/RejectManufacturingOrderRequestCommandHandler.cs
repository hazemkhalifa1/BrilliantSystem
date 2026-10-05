using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.RejectManufacturingOrderRequest
{
    public class RejectManufacturingOrderRequestCommandHandler : ICommandHandler<RejectManufacturingOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RejectManufacturingOrderRequestCommandHandler> _logger;
        private readonly IRequestService _requestService;

        public RejectManufacturingOrderRequestCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RejectManufacturingOrderRequestCommandHandler> logger,
            IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestService = requestService;
        }

        public async Task<bool> Handle(RejectManufacturingOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                    .Query(m => m.RequestId == request.RequestId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (manufacturingOrder is null)
                {
                    _logger.LogError("There is no Manufacturing Order with Request Id {RequestId}", request.RequestId);
                    return false;
                }

                if (manufacturingOrder.Status is ManufacturingOrderStatus.Completed or ManufacturingOrderStatus.Cancelled)
                {
                    _logger.LogError("Manufacturing Order with Request Id {RequestId} is already {Status}.",
                        request.RequestId, manufacturingOrder.Status);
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

                manufacturingOrder.Status = ManufacturingOrderStatus.Cancelled;
                await _unitOfWork.CompleteAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while rejecting manufacturing order request {RequestId}.", request.RequestId);
                return false;
            }
        }
    }
}