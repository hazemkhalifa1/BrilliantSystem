using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.PurchaseOrders.Dtos
{
    public class PurchaseOrderDto
    {
        public Guid Id { get; set; }
        public int PurchaseOrderNum { get; set; }
        public PurchaseOrderStatus Status { get; set; }
        public string Payment { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? FilePath { get; set; }
        public PurchaseOrderType PurchaseOrderType { get; set; }
        public DateOnly ArrivedDate { get; set; }
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public Guid? RequestId { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PurchaseOrderItemDto> Items { get; set; } = new();

        public static Expression<Func<PurchaseOrder, PurchaseOrderDto>> ToDto =>
            p => new PurchaseOrderDto
            {
                Id = p.Id,
                PurchaseOrderNum = p.PurchaseOrderNum,
                Status = p.Status,
                Amount = p.Amount,
                ArrivedDate = p.ArrivedDate,
                Payment = p.Payment,
                PurchaseOrderType = p.PurchaseOrderType,
                SupplierId = p.SupplierId ?? Guid.Empty,
                SupplierName = p.Supplier != null ? p.Supplier.Name : string.Empty,
                RequestId = p.RequestId,
                FilePath = p.FilePath,
                CreatedAt = p.CreatedAt,
                Items = p.OrderItems.Select(oi => new PurchaseOrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : string.Empty,
                    WarehouseId = oi.WarehouseId,
                    WarehouseName = oi.Warehouse != null ? oi.Warehouse.Name : null,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            };
    }
}