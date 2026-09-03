namespace BrilliantSystem.Domain.Entities
{
    public class Cash : BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal Balance { get; set; }
        public List<CashTransaction> CashTransactions { get; set; } = new List<CashTransaction>();
        public List<Advance> Advances { get; set; } = new List<Advance>();
        public List<MonetaryCategory> MonetaryCategories { get; set; } = new List<MonetaryCategory>();
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;
    }
}
