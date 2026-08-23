namespace BrilliantSystem.Domain.Entities
{
    public class BankAccount : BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal Balance { get; set; }
        public Account Account { get; set; } = null!;
        public Guid AccountId { get; set; }
        public Guid BankId { get; set; }
        public Bank Bank { get; set; } = null!;
    }
}
