using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Departments.Commands.UpdateDepartment
{
    public record UpdateDepartmentCommand : IQuery<DepartmentDto>
    {
        public Guid Id { get; set; }
        public Guid? ManagerId { get; set; }
        public string Name { get; set; } = string.Empty;

        public static Department ToEntity(UpdateDepartmentCommand command, ref Department entity)
        {
            entity.Name = command.Name;
            entity.ManagerId = command.ManagerId;
            return entity;
        }
    }
}
