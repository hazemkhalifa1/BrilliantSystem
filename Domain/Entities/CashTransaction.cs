using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class CashTransaction : BaseEntity
    {
        public int CashTransactionNum { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public int DocNum { get; set; }
        public TransactionType TransactionType { get; set; }
        public Guid CashId { get; set; }
        public Guid AccountId { get; set; }
        public Guid AppUserId { get; set; }
        public ApplicationUser AppUser { get; set; } = null!;
        public Cash Cash { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}