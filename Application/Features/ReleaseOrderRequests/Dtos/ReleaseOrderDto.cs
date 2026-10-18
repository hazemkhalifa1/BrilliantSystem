using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos
{
    public class ReleaseOrderDto
    {
        public Guid Id { get; set; }
        public int ReleaseOrderNum { get; set; }
        public Guid RequestId { get; set; }
        public Guid CustomerId { get; set; }
        public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RequestedByName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public List<ReleaseOrderItemDto> ReleaseOrderItemDtos { get; set; } = new List<ReleaseOrderItemDto>();

        public static Expression<Func<ReleaseOrder, ReleaseOrderDto>> ToDto =>
            ro => new ReleaseOrderDto
            {
                Id = ro.Id,
                ReleaseOrderNum = ro.ReleaseOrderNum,
                RequestId = ro.RequestId,
                CustomerId = ro.ProjectId,
                ReleaseDate = ro.ReleaseDate,
                Status = (int)ro.Request.Status,
                CreatedAt = ro.Request.CreatedAt,
                RequestedByName = ro.Request.RequestedBy.Name,
                CustomerName = ro.Project.Customer.Name,
                ReleaseOrderItemDtos =
                    (from item in ro.OrderItems
                     select new ReleaseOrderItemDto
                     {
                         Id = item.Id,
                         ProductId = item.ProductId,
                         Price = item.Price,
                         WarehouseId = item.WarehouseId != null ? item.WarehouseId.Value : Guid.Empty,
                         Quantity = item.Quantity,
                         ProductName = item.Product.Name ?? string.Empty,
                         WarehouseName = item.Warehouse != null ? item.Warehouse.Name : string.Empty
                     }).ToList()
            };
    }
}