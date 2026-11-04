using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos
{
    public class EmployeeHiringDocDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid HiringDocId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string HiringDocName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime? UploadDate { get; set; }
        public bool NoNeed { get; set; }
        public string Notes { get; set; } = string.Empty;

        public static Expression<Func<EmployeeHiringDoc, EmployeeHiringDocDto>> ToDto =>
            ehd => new EmployeeHiringDocDto
            {
                Id = ehd.Id,
                EmployeeId = ehd.EmployeeId,
                HiringDocId = ehd.HiringDocId,
                EmployeeName = ehd.Employee.Name,
                HiringDocName = ehd.HiringDoc.Name,
                FilePath = ehd.FilePath,
                UploadDate = ehd.UploadDate,
                NoNeed = ehd.NoNeed,
                Notes = ehd.Notes
            };

        public static EmployeeHiringDocDto FromEntity(EmployeeHiringDoc ehd) =>
            new EmployeeHiringDocDto
            {
                Id = ehd.Id,
                EmployeeId = ehd.EmployeeId,
                HiringDocId = ehd.HiringDocId,
                FilePath = ehd.FilePath,
                UploadDate = ehd.UploadDate,
                NoNeed = ehd.NoNeed,
                Notes = ehd.Notes
            };

    }
}
