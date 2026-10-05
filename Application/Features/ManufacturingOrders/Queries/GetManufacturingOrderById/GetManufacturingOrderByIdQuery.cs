using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Queries.GetManufacturingOrderById
{
    public record GetManufacturingOrderByIdQuery(Guid Id) : IQuery<ManufacturingOrderDto>;
}