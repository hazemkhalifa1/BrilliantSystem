using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Features.Requests.Commands.AcceptRequest
{
    public class AcceptRequestCommandHandler : ICommandHandler<AcceptRequestCommand, bool>
    {
        private readonly IRequestService _requestService;

        public AcceptRequestCommandHandler(IRequestService requestService)
        {
            _requestService = requestService;
        }

        public async Task<bool> Handle(AcceptRequestCommand request, CancellationToken cancellationToken)
        {
            return await _requestService.AcceptRequestAsync(request.RequestId, request.ApproverId, request.RoleName ?? string.Empty, request.Comment, cancellationToken);
        }
    }
}