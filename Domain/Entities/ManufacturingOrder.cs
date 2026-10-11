using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class ManufacturingOrder : BaseEntity
    {
        public int ManufacturingOrderNum { get; set; }
        public Guid BOMListId { get; set; }
        public BOMList BOMList { get; set; } = null!;

        public int Quantity { get; set; }

        public DateOnly? PlannedDate { get; set; }

        public string Notes { get; set; } = string.Empty;

        public ManufacturingOrderStatus Status { get; set; } = ManufacturingOrderStatus.Planned;

        public Guid RequestId { get; set; }
        public Request Request { get; set; } = null!;
    }
}