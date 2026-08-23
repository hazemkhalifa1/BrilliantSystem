using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierById
{
    public record GetSupplierByIdQuery(Guid Id) : IQuery<SupplierDetalisDto>;

}
