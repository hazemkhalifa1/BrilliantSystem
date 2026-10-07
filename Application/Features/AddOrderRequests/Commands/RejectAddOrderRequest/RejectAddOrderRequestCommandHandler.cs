using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.RejectAddOrderRequest
{
    public class RejectAddOrderRequestCommandHandler : ICommandHandler<RejectAddOrderRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<RejectAddOrderRequestCommandHandler> _logger;

        public RejectAddOrderRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<RejectAddOrderRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(RejectAddOrderRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var addOrder = await _unitOfWork.Repository<AddOrder>()
                    .Query(a => a.RequestId == request.RequestId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (addOrder is null)
                {
                    _logger.LogError("There is no Add Order with Request Id {RequestId}", request.RequestId);
                    return false;
                }

                // RequestService.RejectRequestAsync owns the transaction - opening one
                // here too makes EF reject the nested transaction.
                var rejected = await _requestService.RejectRequestAsync(
                    request.RequestId, request.UserId, request.RoleName, cancellationToken);

                if (!rejected)
                {
                    _logger.LogError("Rejecting the request {RequestId} did not succeed.", request.RequestId);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while rejecting add order request {RequestId}.", request.RequestId);
                return false;
            }
        }
    }
}