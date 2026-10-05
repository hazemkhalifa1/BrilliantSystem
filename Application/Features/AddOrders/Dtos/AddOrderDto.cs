using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.AddOrders.Dtos
{
    public class AddOrderDto
    {
        public Guid Id { get; set; }
        public DateOnly ArrivedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public List<AddOrderItemDto> AddOrderItemDtos { get; set; } = new List<AddOrderItemDto>();

        public static Expression<Func<AddOrder, AddOrderDto>> ToDto =>
            ao => new AddOrderDto
            {
                Id = ao.Id,
                ArrivedDate = ao.ArrivedDate,
                AddOrderItemDtos =
                    (from item in ao.OrderItems
                     let totalStock = item.Product.ProductWarehouses.Sum(w => w.Stock)
                     select new AddOrderItemDto
                     {
                         Id = item.Id,
                         Quantity = item.Quantity,
                         CostPrice = item.Price,
                         NewPrice = ao.Request.Status == RequestStatus.InProgress ?
                         ((item.Product.Price * totalStock)
                                    + (item.Quantity * (item.Price ?? 0m)))
                                   / (item.Quantity + totalStock) :
                         item.NewPrice,
                         ProductName = item.Product.Name ?? string.Empty,
                         WarehouseName = item.Warehouse != null ? item.Warehouse.Name : string.Empty
                     }).ToList()
            };
    }
}
