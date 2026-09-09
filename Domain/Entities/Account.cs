using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Code { get; set; }
        public int Level { get; set; }
        public bool IsLeaf { get; set; }
        public decimal TotalDr { get; set; }
        public decimal TotalCr { get; set; }
        public Guid? ParentAccountId { get; set; }
        public Account? ParentAccount { get; set; }
        public List<Account>? SubAccounts { get; set; }
        public AccountType Type { get; set; }
    }
}