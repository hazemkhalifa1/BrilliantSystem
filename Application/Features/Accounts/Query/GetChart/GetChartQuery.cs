using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetChart
{
    public record GetChartQuery : IQuery<List<AccountDto>>
    {
        public Guid? RootId { get; set; }
    }
}