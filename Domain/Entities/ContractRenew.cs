namespace BrilliantSystem.Domain.Entities
{
    public class ContractRenew : BaseEntity
    {
        public DateOnly RenewDate { get; set; }
        public string? FilePath { get; set; }
        public Employee Employee { get; set; } = null!;
        public Guid EmployeeId { get; set; }
    }
}
