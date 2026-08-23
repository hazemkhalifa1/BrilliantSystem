using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetAllSuppliers
{
    public record GetAllSuppliersQuery : IQuery<List<SupplierDto>>
    {
        public string Search { get; set; } = string.Empty;
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
