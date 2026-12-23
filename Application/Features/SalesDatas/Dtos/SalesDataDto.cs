using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Projects.Dtos;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.SalesDatas.Dtos
{
    public class SalesDataDto
    {
        public Guid Id { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string FactoryType { get; set; } = string.Empty;
        public string FactoryName { get; set; } = string.Empty;
        public string FactoryStatus { get; set; } = string.Empty;
        public List<ContactPersonDto> ContactPeople { get; set; } = new List<ContactPersonDto>();
        public List<ProjectFileDto> ProjectFiles { get; set; } = new List<ProjectFileDto>();
        public string Question { get; set; } = string.Empty;
        public Guid? RequestId { get; set; }

        public static Expression<Func<SalesData, SalesDataDto>> ToDto =>
             s => new SalesDataDto
             {
                 Id = s.Id,
                 CreatedBy = s.CreatedBy.FullName,
                 Location = s.Location,
                 FactoryType = s.FactoryType,
                 FactoryName = s.FactoryName,
                 FactoryStatus = s.FactoryStatus,
                 ContactPeople = s.ContactPeople.Select(cp => new ContactPersonDto
                 {
                     Name = cp.Name,
                     Title = cp.Title,
                     PhoneNumber = cp.PhoneNumber,
                     Email = cp.Email
                 }).ToList(),
                 ProjectFiles = s.ProjectFiles.Select(pf => new ProjectFileDto
                 {
                     Id = pf.Id,
                     FileName = pf.FileName,
                     Url = $"/{pf.FilePath}"
                 }).ToList(),
                 Question = s.Question,
                 RequestId = s.RequestId
             };
    }
}
