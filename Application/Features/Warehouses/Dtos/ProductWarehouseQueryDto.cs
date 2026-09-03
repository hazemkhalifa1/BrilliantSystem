using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Warehouses.Dtos
{
    public class ProductWarehouseQueryForWarehouseDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public static Expression<Func<ProductWarehouse, ProductWarehouseQueryForWarehouseDto>> MapToResponse =>
            pw => new ProductWarehouseQueryForWarehouseDto()
            {
                ProductId = pw.ProductId,
                ProductName = pw.Product.Name,
                Stock = pw.Stock
            };
    }

}
