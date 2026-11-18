using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.Employees.Commands.UploadEmployeeFile
{
    public record UploadEmployeeFileCommand : IQuery<EmployeeDto>
    {
        public Guid EmployeeId { get; set; }
        public EmployeeFileField Field { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
