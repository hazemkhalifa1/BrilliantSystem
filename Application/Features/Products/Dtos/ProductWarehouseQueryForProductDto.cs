using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Products.Dtos
{
    public class ProductWarehouseQueryForProductDto
    {
        public string WarehouseName { get; set; } = string.Empty;
        public Decimal Stock { get; set; }

        public static Func<ProductWarehouse, ProductWarehouseQueryForProductDto> ToDto =>
            pw => new ProductWarehouseQueryForProductDto
            {
                WarehouseName = pw.Warehouse.Name,
                Stock = pw.Stock
            };
    }
}
