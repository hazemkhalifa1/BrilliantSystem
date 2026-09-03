namespace BrilliantSystem.Domain.Entities
{
    public class MonetaryCategory : BaseEntity
    {
        public Guid CashId { get; set; }
        public Cash Cash { get; set; } = null!;
        public decimal Category { get; set; }
        public int Amount { get; set; }

    }
}
