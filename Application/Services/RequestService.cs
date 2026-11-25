using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Services
{
    public class RequestService : IRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RequestService> _logger;
        private readonly INotificationService _notification;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public RequestService(IUnitOfWork unitOfWork, ILogger<RequestService> logger, INotificationService notification, RoleManager<IdentityRole<Guid>> roleManager, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public async Task<RequestDto> GetRequestByIdAsync(Guid requestId, CancellationToken cancellationToken = default)
        {
            var requestDto = await _unitOfWork.Repository<Request>().Query(
                r => r.Id == requestId)
                .Select(RequestDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (requestDto is null)
            {
                _logger.LogWarning("Request not found for ID: {RequestId}", requestId);
                throw new KeyNotFoundException($"Request not found for ID: {requestId}");
            }
            return requestDto;
        }

        public async Task<PagedResult<RequestDto>> GetAssignedRequestsAsync(
            Guid employeeId,
            Guid userId,
            RequestType? requestType,
            Guid departmentId,
            string roleName,
            int page,
            int pageSize)
        {

            var roleId = await _roleManager.Roles.Where(r => r.Name == roleName).Select(r => r.Id).FirstOrDefaultAsync();
            var query = _unitOfWork.Repository<Request>().Query();

            if (roleId != Guid.Empty && roleName == "Admin") { }
            else
            {
                query = query.Where(r =>
                                    (
                                        r.RequestedById == employeeId &&
                                        (requestType != null && r.RequestType == requestType)
                                    )
                                    ||
                                    (
                                        r.WorkflowInstance != null &&
                                        r.WorkflowInstance.Steps.Any(step =>
                                            step.Status == WorkflowInstanceStepStatus.InProgress &&
                                            (
                                                (
                                                    step.WorkflowStep.TargetType == ApprovalTargetType.User &&
                                                    step.WorkflowStep.UserId == userId
                                                )
                                                ||
                                                (
                                                    step.WorkflowStep.TargetType == ApprovalTargetType.Role &&
                                                    step.WorkflowStep.RoleId.HasValue &&
                                                    step.WorkflowStep.RoleId == roleId
                                                )
                                                ||
                                                (
                                                    step.WorkflowStep.TargetType == ApprovalTargetType.Department &&
                                                    (step.AssignedDepartmentId == departmentId || step.WorkflowStep.DepartmentId == departmentId)
                                                )
                                            )
                                        )
                                    )
                                );
            }

            var total = await query.CountAsync();

            var item = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(r => r.RequestedBy)
                .Include(r => r.WorkflowInstance)
                .ThenInclude(wi => wi.Steps)
                .Select(RequestDto.ToDto)
                .ToListAsync();

            return new PagedResult<RequestDto>()
            {
                Items = item,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };

        }

        public async Task<bool> AcceptRequestAsync(Guid requestId, Guid approverId, string roleName, string? comment, CancellationToken cancellationToken = default)
        {
            // Get Request
            var request = await _unitOfWork.Repository<Request>()
                        .Query(r => r.Id == requestId)
                        .Include(r => r.WorkflowInstance)
                        .Include(r => r.WorkflowInstance.Steps)
                        .FirstOrDefaultAsync(cancellationToken);

            if (request is null)
            {
                _logger.LogWarning("Request not found for ID: {RequestId}", requestId);
                throw new KeyNotFoundException($"Request not found for ID: {requestId}");
            }

            // get workflow instance
            var workflowInstance = request.WorkflowInstance;
            if (workflowInstance is null)
            {
                _logger.LogWarning("Workflow instance not found for ID: {WorkflowInstanceId}", request.WorkflowInstanceId);
                throw new KeyNotFoundException($"Workflow instance not found for ID: {request.WorkflowInstanceId}");
            }

            // get current step
            var inProgressSteps = workflowInstance.Steps
                .Where(s => s.Status == WorkflowInstanceStepStatus.InProgress)
                .ToList();

            if (inProgressSteps.Count == 0)
            {
                _logger.LogWarning("No in-progress workflow step found for workflow instance ID: {WorkflowInstanceId}", workflowInstance.Id);
                throw new InvalidOperationException($"No in-progress workflow step found for workflow instance ID: {workflowInstance.Id}");
            }

            if (inProgressSteps.Count > 1)
            {
                _logger.LogWarning("There is more than one workflow step found with status In Progress for workflow instance ID: {WorkflowInstanceId}", workflowInstance.Id);
                throw new InvalidOperationException($"There is more than one workflow step found with status In Progress for workflow instance ID: {workflowInstance.Id}");
            }

            var currentStep = inProgressSteps[0];

            if (currentStep.TargetType == ApprovalTargetType.User && currentStep.AssignedUserId != approverId)
            {
                _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
            }

            var approvedByDepartment = await _unitOfWork.Repository<Employee>().Query(e => e.ApplicationUserId == approverId).Select(e => e.DepartmentId).FirstOrDefaultAsync(cancellationToken);

            if (roleName != "Admin" && approvedByDepartment != Guid.Empty && currentStep.TargetType == ApprovalTargetType.Department && currentStep.AssignedDepartmentId != approvedByDepartment)
            {
                _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
            }

            if (roleName != "Admin")
            {
                var roleId = await _roleManager.Roles.Where(r => r.Name == roleName).Select(r => r.Id).FirstOrDefaultAsync();

                if (currentStep.TargetType == ApprovalTargetType.Role && currentStep.WorkflowStep.RoleId != roleId)
                {
                    _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                    throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
                }
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {

                // approve the current step
                currentStep.Status = WorkflowInstanceStepStatus.Approved;
                currentStep.ActionedAt = DateTime.UtcNow;
                currentStep.ActionedUserId = approverId;
                currentStep.Comment = comment ?? "";
                _unitOfWork.Repository<WorkflowInstanceStep>().Update(currentStep);

                // look for the next step
                var nextStep = await _unitOfWork.Repository<WorkflowInstanceStep>().Query(
                    s => s.WorkflowInstanceId == workflowInstance.Id && s.Order == currentStep.Order + 1)
                    .FirstOrDefaultAsync(cancellationToken);

                if (nextStep is null)
                {
                    // no more steps -> workflow is completed and the request is approved
                    workflowInstance.Status = WorkflowInstanceStatus.Completed;
                    workflowInstance.CompletedAt = DateTime.UtcNow;
                    request.Status = RequestStatus.Approved;

                    _unitOfWork.Repository<WorkflowInstance>().Update(workflowInstance);
                    _unitOfWork.Repository<Request>().Update(request);

                    await _unitOfWork.CompleteAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                }
                else
                {
                    // move the workflow forward to the next step
                    nextStep.Status = WorkflowInstanceStepStatus.InProgress;
                    nextStep.StartedAt = DateTime.UtcNow;
                    _unitOfWork.Repository<WorkflowInstanceStep>().Update(nextStep);

                    await _unitOfWork.CompleteAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    await NotifyStepAssigneesAsync(workflowInstance, nextStep, request, cancellationToken);
                }

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while accepting request and advancing workflow.");
                throw;
            }
        }

        /// <summary>
        /// True when the workflow step currently awaiting approval is the last
        /// step of the workflow. Order-level work (stock changes, numbering,
        /// entering the active list, ...) must only run once the final step is
        /// approved; earlier steps simply advance the request to the next step.
        /// </summary>
        public async Task<bool> IsCurrentStepFinalAsync(Guid requestId, CancellationToken cancellationToken = default)
        {
            var request = await _unitOfWork.Repository<Request>()
                .Query(r => r.Id == requestId)
                .Include(r => r.WorkflowInstance)
                .Include(r => r.WorkflowInstance.Steps)
                .FirstOrDefaultAsync(cancellationToken);

            var steps = request?.WorkflowInstance?.Steps;
            if (steps is null || steps.Count == 0)
                return false;

            var currentStep = steps.FirstOrDefault(s => s.Status == WorkflowInstanceStepStatus.InProgress);
            if (currentStep is null)
                return false;

            return steps.All(s => s.Order <= currentStep.Order);
        }

        private async Task NotifyStepAssigneesAsync(WorkflowInstance workflowInstance, WorkflowInstanceStep step, Request request, CancellationToken cancellationToken)
        {
            var workflowStep = await _unitOfWork.Repository<WorkflowStep>()
                .Query(s => s.Id == step.WorkflowStepId)
                .FirstOrDefaultAsync(cancellationToken);

            if (workflowStep is null)
            {
                _logger.LogWarning("Workflow step not found for ID: {WorkflowStepId}", step.WorkflowStepId);
                return;
            }

            var title = $"New approval required for {request.RequestType.ToString()}";
            var message = $"Request {request.Id} is waiting for your approval on {request.RequestType}.";

            switch (workflowStep.TargetType)
            {
                case ApprovalTargetType.User:
                    if (workflowStep.UserId.HasValue)
                        await _notification.SendToUserAsync(workflowStep.UserId.Value, title, message, cancellationToken);
                    break;
                case ApprovalTargetType.Department:
                    var departmentId = (request.RequestType == RequestType.LeaveRequest || request.RequestType == RequestType.ExitPermitRequest) ? step.AssignedDepartmentId : step.WorkflowStep.DepartmentId;
                    if (departmentId.HasValue)
                        await _notification.SendToDepartmentAsync(departmentId.Value, title, message, cancellationToken);
                    break;
                case ApprovalTargetType.Role:
                    var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Id == workflowStep.RoleId);
                    if (role is null)
                    {
                        _logger.LogWarning("Role not found for ID: {RoleId}", workflowStep.RoleId);
                        throw new KeyNotFoundException($"Role not found for ID: {workflowStep.RoleId}");
                    }
                    await _notification.SendToRoleAsync(role.Name, title, message, cancellationToken);
                    break;
                default:
                    break;
            }
        }

        public async Task<Guid> AddRequestAsync(Guid employeeId, RequestType requestType, string? description = null, CancellationToken cancellationToken = default)
        {
            // Get Employee
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(employeeId);

            if (employee is null)
            {
                employee = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.ApplicationUserId == employeeId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (employee is not null)
                    employeeId = employee.Id;
            }

            if (employee is null)
            {
                _logger.LogWarning("Employee not found for ID: {EmployeeId}", employeeId);
                throw new KeyNotFoundException($"Employee not found for ID: {employeeId}");
            }

            // Get the workflow by ID
            var workflow = await _unitOfWork.Repository<Workflow>().Query(w => w.RequestType == requestType)
                .Include(w => w.Steps)
                .FirstOrDefaultAsync(cancellationToken);

            if (workflow is null)
            {
                _logger.LogWarning("Workflow not found for request type: {RequestType}", requestType);
                throw new KeyNotFoundException($"Workflow not found for request type: {requestType}");
            }

            // Create a new request
            var request = new Request
            {
                RequestedById = employeeId,
                RequestType = requestType, // Example request type
                Status = RequestStatus.InProgress,
                Description = string.IsNullOrWhiteSpace(description) ? null : description
            };

            // Create a new workflow instance
            var workflowInstance = new WorkflowInstance
            {
                WorkflowId = workflow.Id,
                Status = WorkflowInstanceStatus.InProgress,
                RequestId = request.Id,
                StartedAt = DateTime.Now,

            };

            // Create workflow instance steps based on the workflow steps
            var steps = workflow.Steps.OrderBy(s => s.Order).Select(s => new WorkflowInstanceStep
            {
                Order = s.Order,
                Status = s.Order == 1 ? WorkflowInstanceStepStatus.InProgress : WorkflowInstanceStepStatus.Waiting,
                WorkflowStepId = s.Id,
                WorkflowInstanceId = workflowInstance.Id,
                AssignedUserId = s.TargetType == ApprovalTargetType.User ? s.UserId : null,
                AssignedDepartmentId = (s.TargetType == ApprovalTargetType.Department && requestType == RequestType.LeaveRequest) ? employee.DepartmentId : s.DepartmentId,
                TargetType = s.TargetType,
                StartedAt = s.Order == 1 ? DateTime.Now : null
            }).ToList();

            // Add the request, workflow instance, and steps to the unit of work.
            await _unitOfWork.Repository<Request>().AddAsync(request, cancellationToken);
            await _unitOfWork.Repository<WorkflowInstance>().AddAsync(workflowInstance, cancellationToken);
            foreach (var step in steps)
                await _unitOfWork.Repository<WorkflowInstanceStep>().AddAsync(step, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            var firstStep = workflow.Steps.Where(s => s.Order == 1).FirstOrDefault();

            if (firstStep is null)
            {
                _logger.LogWarning("Fist Step not found");
                throw new KeyNotFoundException($"Fist Step not found");
            }

            var Title = $"Receved a {request.RequestType.ToString()}";

            var message = $"{employee.Name} submitted a new {request.RequestType} request. Your approval is required.";

            switch (firstStep.TargetType)
            {
                case ApprovalTargetType.User:
                    await _notification.SendToUserAsync(firstStep.UserId.Value, Title, message, cancellationToken);
                    break;
                case ApprovalTargetType.Department:
                    await _notification.SendToDepartmentAsync(employee.DepartmentId, Title, message, cancellationToken);
                    break;
                case ApprovalTargetType.Role:
                    var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Id == firstStep.RoleId);
                    if (role is null)
                    {
                        _logger.LogWarning("Role not found for ID: {RoleId}", firstStep.RoleId);
                        throw new KeyNotFoundException($"Role not found for ID: {firstStep.RoleId}");
                    }
                    await _notification.SendToRoleAsync(role.Name, Title, message, cancellationToken);
                    break;
                default:
                    break;
            }

            return request.Id;
        }

        public async Task<bool> CancelRequestAsync(Guid requestId, Guid employeeId, CancellationToken cancellationToken = default)
        {
            // Get Request
            var request = await _unitOfWork.Repository<Request>()
                        .Query(r => r.Id == requestId)
                        .Include(r => r.WorkflowInstance)
                        .Include(r => r.WorkflowInstance.Steps)
                        .FirstOrDefaultAsync(cancellationToken);

            if (request is null)
            {
                _logger.LogWarning("Request not found for ID: {RequestId}", requestId);
                throw new KeyNotFoundException($"Request not found for ID: {requestId}");
            }

            var workflowInstance = request.WorkflowInstance;
            if (workflowInstance is null)
            {
                _logger.LogWarning("Workflow instance not found for ID: {WorkflowInstanceId}", request.WorkflowInstanceId);
                throw new KeyNotFoundException($"Workflow instance not found for ID: {request.WorkflowInstanceId}");
            }

            var inProgressSteps = workflowInstance.Steps
                .Where(s => s.Status == WorkflowInstanceStepStatus.InProgress)
                .ToList();

            if (inProgressSteps.Count == 0)
            {
                _logger.LogWarning("No in-progress workflow step found for workflow instance ID: {WorkflowInstanceId}", workflowInstance.Id);
                throw new InvalidOperationException($"No in-progress workflow step found for workflow instance ID: {workflowInstance.Id}");
            }

            var currentStep = inProgressSteps[0];

            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.RequestedById, cancellationToken);

            var isRequester = employee is not null && employee.Id == employeeId;

            if (!isRequester)
            {
                _logger.LogWarning("User ID {UserId} is not allowed to cancel request ID: {RequestId}", employeeId, request.Id);
                throw new InvalidOperationException($"User ID {employeeId} is not allowed to cancel request ID: {request.Id}");
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                currentStep.Status = WorkflowInstanceStepStatus.Cancelled;
                currentStep.ActionedAt = DateTime.UtcNow;
                _unitOfWork.Repository<WorkflowInstanceStep>().Update(currentStep);

                workflowInstance.Status = WorkflowInstanceStatus.Cancelled;
                workflowInstance.CompletedAt = DateTime.UtcNow;
                request.Status = RequestStatus.Cancelled;

                _unitOfWork.Repository<WorkflowInstance>().Update(workflowInstance);
                _unitOfWork.Repository<Request>().Update(request);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while cancelling request {RequestId}.", request.Id);
                throw;
            }
        }

        public async Task<bool> RejectRequestAsync(Guid requestId, Guid approverId, string roleName, CancellationToken cancellationToken = default)
        {
            // Get Request
            var request = await _unitOfWork.Repository<Request>()
                        .Query(r => r.Id == requestId)
                        .Include(r => r.WorkflowInstance)
                        .Include(r => r.WorkflowInstance.Steps)
                        .FirstOrDefaultAsync(cancellationToken);

            if (request is null)
            {
                _logger.LogWarning("Request not found for ID: {RequestId}", requestId);
                throw new KeyNotFoundException($"Request not found for ID: {requestId}");
            }

            var workflowInstance = request.WorkflowInstance;
            if (workflowInstance is null)
            {
                _logger.LogWarning("Workflow instance not found for ID: {WorkflowInstanceId}", request.WorkflowInstanceId);
                throw new KeyNotFoundException($"Workflow instance not found for ID: {request.WorkflowInstanceId}");
            }

            var inProgressSteps = workflowInstance.Steps
                .Where(s => s.Status == WorkflowInstanceStepStatus.InProgress)
                .ToList();

            if (inProgressSteps.Count == 0)
            {
                _logger.LogWarning("No in-progress workflow step found for workflow instance ID: {WorkflowInstanceId}", workflowInstance.Id);
                throw new InvalidOperationException($"No in-progress workflow step found for workflow instance ID: {workflowInstance.Id}");
            }

            if (inProgressSteps.Count > 1)
            {
                _logger.LogWarning("There is more than one workflow step found with status In Progress for workflow instance ID: {WorkflowInstanceId}", workflowInstance.Id);
                throw new InvalidOperationException($"There is more than one workflow step found with status In Progress for workflow instance ID: {workflowInstance.Id}");
            }

            var currentStep = inProgressSteps[0];

            if (currentStep.TargetType == ApprovalTargetType.User && currentStep.AssignedUserId != approverId)
            {
                _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
            }

            var rejectedByDepartment = await _unitOfWork.Repository<Employee>().Query(e => e.ApplicationUserId == approverId).Select(e => e.DepartmentId).FirstOrDefaultAsync(cancellationToken);

            if (roleName != "Admin" && rejectedByDepartment != Guid.Empty && currentStep.TargetType == ApprovalTargetType.Department && currentStep.AssignedDepartmentId != rejectedByDepartment)
            {
                _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
            }

            if (roleName != "Admin")
            {
                var roleId = await _roleManager.Roles.Where(r => r.Name == roleName).Select(r => r.Id).FirstOrDefaultAsync();

                if (currentStep.TargetType == ApprovalTargetType.Role && currentStep.WorkflowStep.RoleId != roleId)
                {
                    _logger.LogWarning("Approver ID {ApproverId} is not assigned to the current workflow step for workflow instance ID: {WorkflowInstanceId}", approverId, workflowInstance.Id);
                    throw new InvalidOperationException($"Approver ID {approverId} is not assigned to the current workflow step for workflow instance ID: {workflowInstance.Id}");
                }
            }

            await using var transaction = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                currentStep.Status = WorkflowInstanceStepStatus.Rejected;
                currentStep.ActionedAt = DateTime.UtcNow;
                currentStep.ActionedUserId = approverId;
                _unitOfWork.Repository<WorkflowInstanceStep>().Update(currentStep);

                workflowInstance.Status = WorkflowInstanceStatus.Rejected;
                workflowInstance.CompletedAt = DateTime.UtcNow;
                request.Status = RequestStatus.Rejected;

                _unitOfWork.Repository<WorkflowInstance>().Update(workflowInstance);
                _unitOfWork.Repository<Request>().Update(request);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while rejecting request {RequestId}.", request.Id);
                throw;
            }
        }
    }
}