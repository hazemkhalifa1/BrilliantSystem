using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Workflows.Dtos
{
    public record WorkflowDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public RequestType RequestType { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<WorkflowStepDto> WorkflowStepDtos { get; set; } = new List<WorkflowStepDto>();

        public static Expression<Func<Workflow, WorkflowDto>> FromEntity =>
            workflow => new WorkflowDto
            {
                Id = workflow.Id,
                Name = workflow.Name,
                RequestType = workflow.RequestType,
                CreatedAt = workflow.CreatedAt,
                WorkflowStepDtos = workflow.Steps
                    .OrderBy(step => step.Order)
                    .Select(step => new WorkflowStepDto
                    {
                        Id = step.Id,
                        Order = step.Order,
                        TargetType = step.TargetType,
                        RoleId = step.RoleId,
                        DepartmentId = step.DepartmentId,
                        UserId = step.UserId,
                        RoleName = step.Role != null ? step.Role.Name : null,
                        DepartmentName = step.Department != null ? step.Department.Name : null,
                        UserName = step.User != null ? step.User.UserName : null
                    })
                    .ToList()
            };
    }
}
