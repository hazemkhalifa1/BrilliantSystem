using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDoc
{
    public record UpdateEmployeeHiringDocCommand : IQuery<EmployeeHiringDocDto>
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid HiringDocId { get; set; }
        public bool NoNeed { get; set; }
        public string? Notes { get; set; }
        public IFormFile? File { get; set; }

        public static EmployeeHiringDoc ToEntity(UpdateEmployeeHiringDocCommand command, ref EmployeeHiringDoc entity, string filePath)
        {
            entity.EmployeeId = command.EmployeeId;
            entity.HiringDocId = command.HiringDocId;
            entity.FilePath = filePath;
            entity.NoNeed = command.NoNeed;
            entity.Notes = command.Notes ?? string.Empty;
            entity.UploadDate = command.NoNeed ? null : DateTime.UtcNow;
            return entity;
        }
    }
}
