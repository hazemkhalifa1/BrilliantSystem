using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetAccountBranch
{
    public record GetAccountBranchQuery : IQuery<List<AccountDto>>
    {
        public Guid LeafId { get; set; }
    }
}