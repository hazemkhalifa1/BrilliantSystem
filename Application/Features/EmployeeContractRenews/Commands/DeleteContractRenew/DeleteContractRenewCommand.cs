using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Commands.DeleteContractRenew
{
    public record DeleteContractRenewCommand(Guid Id) : ICommand<bool>;

}
