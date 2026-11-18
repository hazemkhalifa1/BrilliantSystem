using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetAllContractRenews
{
    public record GetAllContractRenewsQuery : IQuery<PagedResult<ContractRenewDto>>
    {
        public Guid? EmployeeId { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
