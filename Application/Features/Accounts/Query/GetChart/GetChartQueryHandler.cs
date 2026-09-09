using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetChart
{
    public class GetChartQueryHandler : IQueryHandler<GetChartQuery, List<AccountDto>>
    {
        private readonly IAccountService _accService;

        public GetChartQueryHandler(IAccountService accService)
        {
            _accService = accService;
        }

        public async Task<List<AccountDto>> Handle(GetChartQuery request, CancellationToken cancellationToken)
        {
            var accounts = await _accService.GetChartAsync(request.RootId, cancellationToken);
            return accounts;
        }
    }
}