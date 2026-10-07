using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrders.Dtos;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAddOrderById
{
    public record GetAddOrderByIdQuery(Guid AddOrderId) : IQuery<AddOrderDto>;
}
