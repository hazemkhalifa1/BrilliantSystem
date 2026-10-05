using BrilliantSystem.Application.Features.AddOrders.Dtos;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Dtos
{
    public record AddOrderRequestDto
    {
        public RequestDto RequestDto { get; set; } = null!;
        public AddOrderDto OrderDto { get; set; } = null!;
    }
}