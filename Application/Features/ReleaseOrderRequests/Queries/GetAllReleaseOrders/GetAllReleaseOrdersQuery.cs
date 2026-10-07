using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetAllReleaseOrders
{
    public record GetAllReleaseOrdersQuery : IQuery<PagedResult<ReleaseOrderDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid EmployeeId { get; set; }
    }
}