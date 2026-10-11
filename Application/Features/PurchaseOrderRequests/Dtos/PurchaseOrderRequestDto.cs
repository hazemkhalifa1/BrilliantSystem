using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Dtos
{
    public record PurchaseOrderRequestDto
    {
        public RequestDto RequestDto { get; set; } = null!;
        public PurchaseOrderDto PurchaseOrderDto { get; set; } = null!;

        public static Expression<Func<PurchaseOrder, PurchaseOrderRequestDto>> FromEntity =>
            p => new PurchaseOrderRequestDto
            {
                PurchaseOrderDto = PurchaseOrderDto.ToDto.Compile()(p),
                RequestDto = RequestDto.FromEntiy(p.Request!)
            };
    }
}