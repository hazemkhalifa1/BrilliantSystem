using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee
{
    public record DeleteEmployeeCommand(Guid Id) : IQuery<bool>;
}
