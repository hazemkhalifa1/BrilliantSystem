using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.CreateBOQRequest
{
    public class CreateBOQRequestCommandHandler : ICommandHandler<CreateBOQRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<CreateBOQRequestCommandHandler> _logger;
        public CreateBOQRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<CreateBOQRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateBOQRequestCommand request, CancellationToken cancellationToken)
        {
            var salesData = await _unitOfWork.Repository<SalesData>().GetByIdAsync(request.SalesDataId, cancellationToken);

            if (salesData is null)
                throw new KeyNotFoundException($"SalesData with Id {request.SalesDataId} not found.");

            var requestId = await _requestService.AddRequestAsync(request.EmployeeId, RequestType.BOQRequest, request.Description, cancellationToken);

            salesData.RequestId = requestId;

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to create BOQ request for SalesData with Id {SalesDataId}", request.SalesDataId);
                throw new Exception("Failed to create BOQ request.");
            }

            return true;
        }
    }
}
