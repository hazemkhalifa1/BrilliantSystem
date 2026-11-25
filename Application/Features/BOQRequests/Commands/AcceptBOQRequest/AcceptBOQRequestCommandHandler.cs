using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.AcceptBOQRequest
{
    public class AcceptBOQRequestCommandHandler : ICommandHandler<AcceptBOQRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ILogger<AcceptBOQRequestCommandHandler> _logger;

        public AcceptBOQRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ILogger<AcceptBOQRequestCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _logger = logger;
        }

        public async Task<bool> Handle(AcceptBOQRequestCommand request, CancellationToken cancellationToken)
        {
            await _requestService.AcceptRequestAsync(request.RequestId, request.EmployeeId, request.RoleName, request.Comment, cancellationToken);

            return true;
        }
    }
}