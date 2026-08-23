using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccountCommand
{
    public record CreateAccountCommand : IQuery<AccountDto>
    {
        public int PearntCode { get; set; }
        public int Leval { get; set; }
        public bool IsLeaf { get; set; }
        public AccountType AccountType { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
