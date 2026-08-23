using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos
{
    public class EmployeeHiringDocDto
    {
        public Guid Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string HiringDocName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime? UploadDate { get; set; }

        public static Expression<Func<EmployeeHiringDoc, EmployeeHiringDocDto>> ToDto =>
            ehd => new EmployeeHiringDocDto
            {
                Id = ehd.Id,
                EmployeeName = ehd.Employee.Name,
                HiringDocName = ehd.HiringDoc.Name,
                FilePath = ehd.FilePath,
                UploadDate = ehd.UploadDate
            };
    }
}
