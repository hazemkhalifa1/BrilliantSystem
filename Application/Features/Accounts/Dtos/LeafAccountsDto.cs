using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Accounts.Dtos
{
    public class LeafAccountsDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ParentName { get; set; } = string.Empty;
        public int Level { get; set; }
        public bool IsLeaf { get; set; }
        public AccountType Type { get; set; }
    }
}
