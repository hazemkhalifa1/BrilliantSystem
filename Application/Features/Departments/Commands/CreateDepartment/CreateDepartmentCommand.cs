using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Departments.Commands.CreateDepartment
{
    public record CreateDepartmentCommand : IQuery<bool>
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ManagerId { get; set; }

        public static Department ToEntity(CreateDepartmentCommand command)
        {
            return new Department
            {
                Name = command.Name,
                ManagerId = command.ManagerId
            };
        }
    }
}
