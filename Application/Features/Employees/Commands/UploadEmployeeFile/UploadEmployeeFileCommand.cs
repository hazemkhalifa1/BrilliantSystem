using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.Employees.Commands.UploadEmployeeFile
{
    public record UploadEmployeeFileCommand : IQuery<bool>
    {
        public Guid EmployeeId { get; set; }
        public EmployeeFileField Field { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
