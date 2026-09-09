using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccount
{
    public record CreateAccountCommand : ICommand<Guid>
    {
        public int ParentCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public AccountType Type { get; set; } = AccountType.Assets;
    }
}