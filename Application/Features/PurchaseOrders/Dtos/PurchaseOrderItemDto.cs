using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Dtos
{
    public class PurchaseOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public Guid? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        public decimal Quantity { get; set; }
        public decimal? Price { get; set; }

        public static Expression<Func<OrderItem, PurchaseOrderItemDto>> ToDto =>
            oi => new PurchaseOrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product != null ? oi.Product.Name : string.Empty,
                WarehouseId = oi.WarehouseId,
                WarehouseName = oi.Warehouse != null ? oi.Warehouse.Name : null,
                Quantity = oi.Quantity,
                Price = oi.Price
            };
    }
}