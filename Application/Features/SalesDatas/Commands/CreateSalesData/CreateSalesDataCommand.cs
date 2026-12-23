using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Projects.Commands;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData
{
    public record CreateSalesDataCommand : ICommand<bool>
    {
        public Guid CreatedById { get; set; }
        public string Location { get; set; } = null!;
        public string FactoryType { get; set; } = null!;
        public string FactoryName { get; set; } = null!;
        public string FactoryStatus { get; set; } = null!;
        public List<ContactPersonDto> ContactPeople { get; set; } = new List<ContactPersonDto>();
        public List<ProjectFileInput> ProjectFiles { get; set; } = new List<ProjectFileInput>();
        public string Question { get; set; } = null!;

        public static SalesData ToEntity(CreateSalesDataCommand command)
            => new SalesData
            {
                CreatedById = command.CreatedById,
                Location = command.Location,
                FactoryName = command.FactoryName,
                FactoryStatus = command.FactoryStatus,
                FactoryType = command.FactoryType,
                ContactPeople = command.ContactPeople.Select(cp => new ContactPerson
                {
                    Name = cp.Name,
                    Title = cp.Title,
                    PhoneNumber = cp.PhoneNumber,
                    Email = cp.Email
                }).ToList(),
                ProjectFiles = command.ProjectFiles.Select(pf => new ProjectFile
                {
                    FileName = pf.FileName,
                    FilePath = pf.FilePath
                }).ToList(),
                Question = command.Question
            };
    }
}
