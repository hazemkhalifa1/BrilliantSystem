using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.AddOrders.Dtos
{
    public class AddOrderDto
    {
        public Guid Id { get; set; }
        public int AddOrderNum { get; set; }
        public Guid RequestId { get; set; }
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RequestedByName { get; set; } = string.Empty;
        public List<AddOrderItemDto> AddOrderItemDtos { get; set; } = new List<AddOrderItemDto>();

        public static Expression<Func<AddOrder, AddOrderDto>> ToDto =>
            ao => new AddOrderDto
            {
                Id = ao.Id,
                AddOrderNum = ao.AddOrderNum,
                RequestId = ao.RequestId,
                ArrivedDate = ao.ArrivedDate,
                Status = (int)ao.Request.Status,
                CreatedAt = ao.Request.CreatedAt,
                RequestedByName = ao.Request.RequestedBy.Name,
                AddOrderItemDtos =
                    (from item in ao.OrderItems
                     let totalStock = item.Product.ProductWarehouses.Sum(w => w.Stock)
                     select new AddOrderItemDto
                     {
                         Id = item.Id,
                         ProductId = item.ProductId,
                         WarehouseId = item.WarehouseId != null ? item.WarehouseId.Value : Guid.Empty,
                         Quantity = item.Quantity,
                         CostPrice = item.Price,
                         NewPrice = ao.Request.Status == RequestStatus.InProgress ?
                         ((item.Product.PurchasePrice * totalStock)
                                    + (item.Quantity * (item.Price ?? 0m)))
                                   / (item.Quantity + totalStock) :
                         item.NewPrice,
                         ProductName = item.Product.Name ?? string.Empty,
                         WarehouseName = item.Warehouse != null ? item.Warehouse.Name : string.Empty
                     }).ToList()
            };
    }
}
