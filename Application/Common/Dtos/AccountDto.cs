using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Common.Dtos
{
    public class AccountDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public bool IsLeaf { get; set; }
        public AccountType Type { get; set; }
        public List<AccountDto> Children { get; set; } = new();
    }
}
