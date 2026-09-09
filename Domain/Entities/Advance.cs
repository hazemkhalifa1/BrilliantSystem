using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Advance : BaseEntity
    {
        public int AdvanceNum { get; set; }
        public decimal Amount { get; set; }
        public int DocNum { get; set; }
        public string EmployeeName { get; set; } = null!;
        public AdvanceStutas AdvanceStutas { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public List<CashTransaction> CashTransactions { get; set; } = new List<CashTransaction>();
        public Guid CashId { get; set; }
        public Cash Cash { get; set; } = null!;
    }
}