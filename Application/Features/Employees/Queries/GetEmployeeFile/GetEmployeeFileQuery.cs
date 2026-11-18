using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeFile
{
    public record GetEmployeeFileQuery : IQuery<string>
    {
        public Guid EmployeeId { get; set; }
        public EmployeeFileField Field { get; set; }
        public int Index { get; set; }
    }
}
