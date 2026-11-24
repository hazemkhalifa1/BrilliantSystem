using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;

namespace BrilliantSystem.Application.Features.SalesDatas.Queries.GetAllSalesData
{
    public record GetAllSalesDataQuery : IQuery<PagedResult<SalesDataDto>>
    {
        public string Search { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
