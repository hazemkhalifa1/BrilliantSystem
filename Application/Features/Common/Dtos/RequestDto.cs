using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class RequestDto
    {
        public Guid Id { get; set; }

        public RequestType RequestType { get; set; }

        public Guid RequestedById { get; set; }

        public string RequestedByName { get; set; } = null!;

        public RequestStatus Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public WorkflowInstanceDto? WorkflowInstance { get; set; }

        public static Expression<Func<Request, RequestDto>> ToDto =>
            r => new RequestDto
            {
                Id = r.Id,
                RequestType = r.RequestType,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                Description = r.Description,
                RequestedByName = r.RequestedBy.Name,
                RequestedById = r.RequestedBy.Id,
                WorkflowInstance = r.WorkflowInstance == null ? null : new WorkflowInstanceDto
                {
                    Id = r.WorkflowInstance.Id,
                    WorkflowId = r.WorkflowInstance.WorkflowId,
                    Status = r.WorkflowInstance.Status,
                    StartedAt = r.WorkflowInstance.StartedAt,
                    CompletedAt = r.WorkflowInstance.CompletedAt,
                    Steps = r.WorkflowInstance.Steps.Select(s => new WorkflowInstanceStepDto
                    {
                        Id = s.Id,
                        Order = s.Order,
                        ActionedUserId = s.ActionedUserId,
                        ActionedUserName = s.ActionedUser != null ? s.ActionedUser.FullName : string.Empty,
                        AssignedUserId = s.AssignedUserId,
                        AssignedUserName = s.AssignedUser != null ? s.AssignedUser.FullName : s.AssignedDepartment != null ? s.AssignedDepartment.Name : s.WorkflowStep.Role != null ? s.WorkflowStep.Role.Name : string.Empty,
                        TargetType = s.WorkflowStep.TargetType,
                        Status = s.Status,
                        StartedAt = s.StartedAt,
                        ActionedAt = s.ActionedAt,
                        Comment = s.Comment,
                        AttachmentUrl = s.AttachmentUrl,
                        AttachmentFileName = s.AttachmentFileName
                    }).ToList()
                }
            };

        public static RequestDto FromEntiy(Request r)
            => new RequestDto
            {
                Id = r.Id,
                RequestType = r.RequestType,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                Description = r.Description,
                RequestedByName = r.RequestedBy.Name,
                RequestedById = r.RequestedBy.Id,
                WorkflowInstance = r.WorkflowInstance == null ? null : new WorkflowInstanceDto
                {
                    Id = r.WorkflowInstance.Id,
                    WorkflowId = r.WorkflowInstance.WorkflowId,
                    Status = r.WorkflowInstance.Status,
                    StartedAt = r.WorkflowInstance.StartedAt,
                    CompletedAt = r.WorkflowInstance.CompletedAt,
                    Steps = r.WorkflowInstance.Steps.Select(s => new WorkflowInstanceStepDto
                    {
                        Id = s.Id,
                        Order = s.Order,
                        ActionedUserId = s.ActionedUserId,
                        ActionedUserName = s.ActionedUser != null ? s.ActionedUser.FullName : string.Empty,
                        AssignedUserId = s.AssignedUserId,
                        AssignedUserName = s.AssignedUser != null ? s.AssignedUser.FullName : s.AssignedDepartment != null ? s.AssignedDepartment.Name : s.WorkflowStep.Role != null ? s.WorkflowStep.Role.Name : string.Empty,
                        TargetType = s.WorkflowStep.TargetType,
                        Status = s.Status,
                        StartedAt = s.StartedAt,
                        ActionedAt = s.ActionedAt,
                        Comment = s.Comment,
                        AttachmentUrl = s.AttachmentUrl,
                        AttachmentFileName = s.AttachmentFileName
                    }).ToList()
                }
            };

    }
}
