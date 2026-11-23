using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class ExitPermit : BaseEntity
    {
        public DateOnly ExitPermitDate { get; set; }
        public ExitPermitType Type { get; set; }
        public ExitPermitStatus Status { get; set; }
        public double Houers { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Foreign Keys
        public Guid EmployeeId { get; set; }
        public Guid? RequestId { get; set; }

        // Navigation Properties
        public Employee Employee { get; set; } = null!;
        public Request? Request { get; set; }
    }
}
