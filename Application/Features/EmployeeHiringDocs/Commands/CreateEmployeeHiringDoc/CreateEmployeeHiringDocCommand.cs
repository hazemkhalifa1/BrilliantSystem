using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.CreateEmployeeHiringDoc
{
    public record CreateEmployeeHiringDocCommand : IQuery<EmployeeHiringDocDto>
    {
        public Guid EmployeeId { get; set; }
        public Guid HiringDocId { get; set; }
        public bool NoNeed { get; set; }
        public string? Notes { get; set; }
        public IFormFile? File { get; set; }

        public static EmployeeHiringDoc ToEntity(CreateEmployeeHiringDocCommand command, string filePath)
        {
            return new EmployeeHiringDoc
            {
                EmployeeId = command.EmployeeId,
                HiringDocId = command.HiringDocId,
                FilePath = filePath,
                NoNeed = command.NoNeed,
                Notes = command.Notes ?? string.Empty,
                UploadDate = command.NoNeed ? null : DateTime.UtcNow
            };
        }
    }
}
