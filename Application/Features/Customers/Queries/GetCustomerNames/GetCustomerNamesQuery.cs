using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Customers.Queries.GetCustomerNames
{
    public record GetCustomerNamesQuery : IQuery<List<ItemNameDto>>;
}
