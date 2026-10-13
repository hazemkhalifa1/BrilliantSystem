using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Interfaces
{
    public interface IRequestService
    {
        public Task<RequestDto> GetRequestByIdAsync(Guid requestId, CancellationToken cancellationToken = default);
        public Task<bool> AcceptRequestAsync(Guid requestId, Guid approverId, string roleName, string? comment, CancellationToken cancellationToken = default);
        public Task<bool> IsCurrentStepFinalAsync(Guid requestId, CancellationToken cancellationToken = default);
        public Task<Guid> AddRequestAsync(Guid employeeId, Guid WorkflowId, RequestType requestType, string? description = null, CancellationToken cancellationToken = default);
        public Task<bool> RejectRequestAsync(Guid requestId, Guid approverId, string roleName, CancellationToken cancellationToken = default);
        public Task<PagedResult<RequestDto>> GetAssignedRequestsAsync(Guid employeeId, Guid userId, RequestType? requestType, Guid departmentId, string rolename, int page, int pageSize);
        public Task<bool> CancelRequestAsync(Guid requestId, Guid employeeId, CancellationToken cancellationToken = default);
    }
}