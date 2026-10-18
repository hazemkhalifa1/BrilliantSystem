using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class LeaveRecord : BaseEntity
    {
        public DateOnly LeaveDate { get; set; }
        public DateOnly ToDate { get; set; }
        public LeaveReason Reason { get; set; }
        public decimal Days { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Foreign Keys
        public Guid EmployeeId { get; set; }
        public Guid? RequestId { get; set; }

        // Navigation Properties
        public Employee Employee { get; set; } = null!;
        public Request? Request { get; set; }

    }
}