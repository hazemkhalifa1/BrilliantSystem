using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;

namespace BrilliantSystem.Application.Features.Accounts.Commands.UpdateAccountCommand
{
    public record UpdateAccountCommand : IQuery<AccountDto>
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
