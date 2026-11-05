using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDocNotes
{
    public record UpdateEmployeeHiringDocNotesCommand : IQuery<EmployeeHiringDocDto>
    {
        public Guid Id { get; set; }
        public string? Notes { get; set; }
    }
}
