using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Advance : BaseEntity
    {
        public int AdvanceNum { get; set; }
        public decimal Amount { get; set; }
        public string DocNum { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public AdvanceStutas AdvanceStutas { get; set; }
        public DateOnly Date { get; set; }
        public string Description { get; set; } = null!;
        public List<CashTransaction> CashTransactions { get; set; } = new List<CashTransaction>();
        public List<AdvanceMonetaryCategory> AdvanceMonetaryCategories { get; set; } = new List<AdvanceMonetaryCategory>();
        public Guid CashId { get; set; }
        public Cash Cash { get; set; } = null!;
    }

    public class AdvanceMonetaryCategory
    {
        public Guid MonetaryCategoryId { get; set; }
        public MonetaryCategory MonetaryCategory { get; set; } = null!;

        public Guid AdvanceId { get; set; }
        public Advance Advance { get; set; } = null!;

        public int Amount { get; set; }
    }
}