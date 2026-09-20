using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetAllRequests
{
    public class GetAllRequestsQuery : IQuery<PagedResult<RequestDto>>
    {
        public Guid EmployeeId { get; set; }
        public Guid UserId { get; set; }
        public RequestType? requestType { get; set; }
        public string? RoleName { get; set; }
        public int PageSize { get; set; }
        public int Page { get; set; }
        public string? Search { get; set; }
    }
}
