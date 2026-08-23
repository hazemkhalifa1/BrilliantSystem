using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.DeleteEmployeeHiringDoc
{
    public record DeleteEmployeeHiringDocCommand(Guid Id) : IQuery<bool>;
}
