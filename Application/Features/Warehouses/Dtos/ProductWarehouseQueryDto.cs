using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Warehouses.Dtos
{
    public class ProductWarehouseQueryForWarehouseDto
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public static ProductWarehouseQueryForWarehouseDto MapToResponse(ProductWarehouse productWarehouse) => new()
        {
            ProductName = productWarehouse.Product.Name,
            Stock = productWarehouse.Stock
        };
    }

}