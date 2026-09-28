using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Features.Requests.Commands.RejectRequest
{
    public class RejectRequestCommandHandler : ICommandHandler<RejectRequestCommand, bool>
    {
        private readonly IRequestService _requestService;

        public RejectRequestCommandHandler(IRequestService requestService)
        {
            _requestService = requestService;
        }

        public async Task<bool> Handle(RejectRequestCommand request, CancellationToken cancellationToken)
        {
            return await _requestService.RejectRequestAsync(request.RequestId, request.ApproverId, request.RoleName ?? string.Empty, cancellationToken);
        }
    }
}