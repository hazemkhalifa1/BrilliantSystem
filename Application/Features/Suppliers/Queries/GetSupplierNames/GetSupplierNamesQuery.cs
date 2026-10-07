using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierNames
{
    public record GetSupplierNamesQuery : IQuery<List<ItemNameDto>>;
}
