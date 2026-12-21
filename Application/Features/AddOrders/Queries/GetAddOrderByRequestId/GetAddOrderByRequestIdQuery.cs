using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrders.Dtos;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAddOrderByRequestId
{
    public record GetAddOrderByRequestIdQuery(Guid RequestId) : IQuery<AddOrderDto>;
}
