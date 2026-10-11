using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Dtos
{
    public class ManufacturingOrderDto
    {
        public Guid Id { get; set; }
        public int ManufacturingOrderNum { get; set; }
        public Guid BOMListId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public ManufacturingOrderStatus Status { get; set; }
        public Guid? RequestId { get; set; }
        public DateTime CreatedAt { get; set; }

        public static Expression<Func<ManufacturingOrder, ManufacturingOrderDto>> ToDto =>
            m => new ManufacturingOrderDto
            {
                Id = m.Id,
                ManufacturingOrderNum = m.ManufacturingOrderNum,
                BOMListId = m.BOMListId,
                ProductName = m.BOMList != null && m.BOMList.FinalProduct != null ? m.BOMList.FinalProduct.Name : string.Empty,
                Quantity = m.Quantity,
                PlannedDate = m.PlannedDate,
                Notes = m.Notes,
                Status = m.Status,
                RequestId = m.RequestId,
                CreatedAt = m.CreatedAt
            };
    }
}