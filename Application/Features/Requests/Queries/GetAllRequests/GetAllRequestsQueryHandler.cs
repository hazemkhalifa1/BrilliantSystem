using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetAllRequests
{
    internal class GetAllRequestsQueryHandler : IQueryHandler<GetAllRequestsQuery, PagedResult<RequestDto>>
    {
        private readonly IRequestService _requestService;
        private readonly ILogger<GetAllRequestsQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public GetAllRequestsQueryHandler(IRequestService requestService, ILogger<GetAllRequestsQueryHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<RequestDto>> Handle(GetAllRequestsQuery request, CancellationToken cancellationToken)
        {
            var departmentId = await _unitOfWork.Repository<Employee>().Query(e => e.ApplicationUserId == request.UserId).Select(e => e.DepartmentId).FirstOrDefaultAsync(cancellationToken);

            var requests = await _requestService.GetAssignedRequestsAsync(request.EmployeeId, request.UserId, request.requestType, departmentId, request.RoleName, request.Page, request.PageSize);
            return requests;
        }
    }
}
