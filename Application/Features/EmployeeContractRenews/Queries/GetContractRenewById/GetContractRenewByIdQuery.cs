using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetContractRenewById
{
    public record GetContractRenewByIdQuery(Guid Id) : IQuery<ContractRenewDto>;
}
