using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Projects.Commands;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.UpdateSalesData
{
    public record UpdateSalesDataCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Location { get; set; } = null!;
        public string FactoryType { get; set; } = null!;
        public string FactoryName { get; set; } = null!;
        public string FactoryStatus { get; set; } = null!;
        public List<ContactPersonDto> ContactPeople { get; set; } = new List<ContactPersonDto>();
        public List<ProjectFileInput> ProjectFiles { get; set; } = new List<ProjectFileInput>();
        public string Question { get; set; } = null!;

        public static void ToEntity(UpdateSalesDataCommand command, ref SalesData oldEntity)
        {
            oldEntity.Location = command.Location;
            oldEntity.FactoryName = command.FactoryName;
            oldEntity.FactoryStatus = command.FactoryStatus;
            oldEntity.FactoryType = command.FactoryType;
            oldEntity.ContactPeople = command.ContactPeople.Select(cp => new ContactPerson
            {
                Name = cp.Name,
                Title = cp.Title,
                PhoneNumber = cp.PhoneNumber,
                Email = cp.Email
            }).ToList();
            // Files are managed through the dedicated upload/delete endpoints.
            // Keep the existing attachments when the update request doesn't send any.
            if (command.ProjectFiles.Count > 0)
            {
                oldEntity.ProjectFiles = command.ProjectFiles.Select(pf => new ProjectFile
                {
                    FileName = pf.FileName,
                    FilePath = pf.FilePath
                }).ToList();
            }
            oldEntity.Question = command.Question;
        }
    }
}
