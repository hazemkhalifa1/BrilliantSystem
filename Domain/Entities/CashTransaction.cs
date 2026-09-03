using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class CashTransaction : BaseEntity
    {
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public string DocNum { get; set; } = null!;
        public TransactionType TransactionType { get; set; }
        public Guid CashId { get; set; }
        public Guid AccountId { get; set; }
        public Guid AppUserId { get; set; }
        public ApplicationUser AppUser { get; set; } = null!;
        public Cash Cash { get; set; } = null!;
        public Account Account { get; set; } = null!;
        public List<CashTransactionMonetaryCategory> CashTransactionMonetaryCategories { get; set; } = new List<CashTransactionMonetaryCategory>();
    }

    public class CashTransactionMonetaryCategory
    {
        public Guid CashTransactionId { get; set; }
        public CashTransaction CashTransaction { get; set; } = null!;

        public Guid MonetryCategoryId { get; set; }
        public MonetaryCategory MonetaryCategory { get; set; } = null!;

        public int Amount { get; set; }
    }
}