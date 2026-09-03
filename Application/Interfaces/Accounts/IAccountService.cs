using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Interfaces.Accounts
{
    public interface IAccountService
    {
        public Task<Guid> CreateAccountAsync(int pearntCode, string accountName, int level, bool isleave, AccountType type, CancellationToken cancellationToken, Guid? parentId = null);
        public Task<List<AccountDto>> GetAccountBranch(Guid LeafId, CancellationToken cancellationToken);
        public Task<List<AccountDto>> GetChartAsync(Guid? rootId, CancellationToken cancellationToken);
        public Task RenameAccountAsync(Guid accountId, string newName, CancellationToken cancellationToken);
    }
}
