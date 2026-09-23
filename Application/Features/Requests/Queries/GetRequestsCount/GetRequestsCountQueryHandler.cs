using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetRequestsCount
{
    public record GetRequestsCountQuery(Guid UserId, string roleName) : IQuery<TotalRequestsDto>;

    public class TotalRequestsDto
    {
        public int TotalRequest { get; set; }
        public int TotalWaitingRequest { get; set; }
    }

    public class GetRequestsCountQueryHandler : IQueryHandler<GetRequestsCountQuery, TotalRequestsDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;

        public GetRequestsCountQueryHandler(IUnitOfWork unitOfWork, IRequestService requestService)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
        }

        public async Task<TotalRequestsDto> Handle(GetRequestsCountQuery request, CancellationToken cancellationToken)
        {
            var departmentId = await _unitOfWork.Repository<Employee>().Query(e => e.ApplicationUserId == request.UserId).Select(e => e.DepartmentId).FirstOrDefaultAsync(cancellationToken);
            var requests = await _requestService.GetAssignedRequestsAsync(Guid.Empty, request.UserId, null, departmentId, request.roleName, 1, 10000);
            return new TotalRequestsDto { TotalRequest = requests.TotalCount, TotalWaitingRequest = requests.Items.Count(r => r.Status == RequestStatus.InProgress) };
        }
    }
}
