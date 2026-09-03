using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Dtos
{
    public class ProductWarehouseDto
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public decimal Stock { get; set; }

        public static Expression<Func<ProductWarehouse, ProductWarehouseDto>> ToDto =>

            pw => new ProductWarehouseDto
            {
                Id = pw.Id,
                ProductName = pw.Product.Name,
                ProductId = pw.ProductId,
                WarehouseId = pw.WarehouseId,
                WarehouseName = pw.Warehouse.Name,
                Stock = pw.Stock
            };

    }
}
