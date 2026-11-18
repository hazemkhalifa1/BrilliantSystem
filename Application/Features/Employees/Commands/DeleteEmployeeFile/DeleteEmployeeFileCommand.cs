using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployeeFile
{
    public record DeleteEmployeeFileCommand : IQuery<EmployeeDto>
    {
        public Guid EmployeeId { get; set; }
        public EmployeeFileField Field { get; set; }
        public int Index { get; set; }
    }
}
