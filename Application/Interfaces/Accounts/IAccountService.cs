using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Interfaces.Accounts
{
    public interface IAccountService
    {
        public Task<Guid> CreateAccountAsync(int parentCode, string accountName, int level, bool isLeaf, AccountType type, CancellationToken cancellationToken, Guid? parentId = null);
        public void GetAccountBranch(Guid LeafId, out string PartialAccountName, out string SubAccountName, out string MainAccountName, CancellationToken cancellationToken);
        public Task<List<AccountDto>> GetChartAsync(Guid? rootId, CancellationToken cancellationToken);
        public Task RenameAccountAsync(Guid accountId, string newName, CancellationToken cancellationToken);
    }
}
