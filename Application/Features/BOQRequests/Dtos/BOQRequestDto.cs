using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.SalesDatas.Dtos;

namespace BrilliantSystem.Application.Features.BOQRequests.Dtos
{
    public class BOQRequestDto
    {
        public RequestDto Request { get; set; }
        public SalesDataDto SalesData { get; set; }
    }
}
