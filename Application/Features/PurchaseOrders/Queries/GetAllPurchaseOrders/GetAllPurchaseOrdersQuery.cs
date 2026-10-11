using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetAllPurchaseOrders
{
    public record GetAllPurchaseOrdersQuery : IQuery<PagedResult<PurchaseOrderDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid EmployeeId { get; set; }
    }
}