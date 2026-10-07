using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrders.Dtos;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAllAddOrders
{
    public record GetAllAddOrdersQuery : IQuery<PagedResult<AddOrderDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid EmployeeId { get; set; }
    }
}
