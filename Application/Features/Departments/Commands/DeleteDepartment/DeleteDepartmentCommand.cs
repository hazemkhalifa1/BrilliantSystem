using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Departments.Commands.DeleteDepartment
{
    public record DeleteDepartmentCommand(Guid Id) : IQuery<bool>;
}
