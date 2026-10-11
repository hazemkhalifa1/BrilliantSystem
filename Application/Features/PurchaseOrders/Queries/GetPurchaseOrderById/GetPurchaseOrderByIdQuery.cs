using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.PurchaseOrders.Dtos;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Queries.GetPurchaseOrderById
{
    public record GetPurchaseOrderByIdQuery(Guid Id) : IQuery<PurchaseOrderDto>;
}