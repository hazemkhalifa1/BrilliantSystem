using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Accounts.Dtos;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetLeafAccounts
{
    public record GetLeafAccountsQuery : IQuery<List<LeafAccountsDto>>;
}
