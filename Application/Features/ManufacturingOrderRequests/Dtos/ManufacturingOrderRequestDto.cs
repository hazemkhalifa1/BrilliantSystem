using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Dtos
{
    public record ManufacturingOrderRequestDto
    {
        public RequestDto RequestDto { get; set; } = null!;
        public ManufacturingOrderDto ManufacturingOrderDto { get; set; } = null!;

        public static Expression<Func<ManufacturingOrder, ManufacturingOrderRequestDto>> FromEntity =>
            m => new ManufacturingOrderRequestDto
            {
                ManufacturingOrderDto = ManufacturingOrderDto.ToDto.Compile()(m),
                RequestDto = RequestDto.FromEntiy(m.Request)
            };
    }
}