namespace BrilliantSystem.Domain.Entities
{
    public class Bank : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;
        public List<BankAccount> BankAccounts { get; set; } = null!;
    }
}
