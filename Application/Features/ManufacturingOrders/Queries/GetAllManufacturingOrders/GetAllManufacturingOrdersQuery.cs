using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetAllManufacturingOrders
{
    public record GetAllManufacturingOrdersQuery : IQuery<PagedResult<ManufacturingOrderDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid EmployeeId { get; set; }
    }
}