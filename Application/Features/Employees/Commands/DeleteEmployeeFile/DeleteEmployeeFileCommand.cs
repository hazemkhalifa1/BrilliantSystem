using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployeeFile
{
    public record DeleteEmployeeFileCommand : IQuery<bool>
    {
        public Guid EmployeeId { get; set; }
        public EmployeeFileField Field { get; set; }
        public int Index { get; set; }
    }
}
