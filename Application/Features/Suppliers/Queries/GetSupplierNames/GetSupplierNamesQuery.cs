using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierNames
{
    public record GetSupplierNamesQuery(PurchaseOrderType SupplierType) : IQuery<List<ItemNameDto>>;
}
