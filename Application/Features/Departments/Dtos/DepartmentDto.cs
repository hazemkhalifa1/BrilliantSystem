using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Departments.Dtos
{
    public class DepartmentDto
    {
        public Guid Id { get; set; }
        public Guid? ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public static Expression<Func<Department, DepartmentDto>> ToDto =>

            d => new DepartmentDto { Id = d.Id, ManagerId = d.ManagerId, Name = d.Name, ManagerName = d.Manager.Name ?? string.Empty };

    }
}
