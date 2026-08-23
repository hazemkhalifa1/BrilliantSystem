using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Code { get; set; }
        public int Level { get; set; }
        public bool IsLeaf { get; set; }
        public Guid? PearntAccountId { get; set; }
        public Account? PearntAccount { get; set; }
        public List<Account>? SubAccounts { get; set; }
        public AccountType Type { get; set; }
    }
}