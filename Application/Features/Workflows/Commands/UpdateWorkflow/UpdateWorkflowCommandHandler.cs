using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Workflows.Commands.UpdateWorkflow
{
    public class UpdateWorkflowCommandHandler : ICommandHandler<UpdateWorkflowCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateWorkflowCommandHandler> _logger;

        public UpdateWorkflowCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateWorkflowCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateWorkflowCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var oldWorkflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.Id == request.Id)
                    .Include(w => w.Steps)
                    .FirstOrDefaultAsync(cancellationToken);

                if (oldWorkflow is null)
                {
                    _logger.LogWarning("Workflow with Id {WorkflowId} not found.", request.Id);
                    throw new NotFoundException($"Workflow with Id {request.Id} not found.");
                }

                oldWorkflow.Name = request.Name;
                oldWorkflow.RequestType = request.RequestType;

                // Snapshot existing steps before AddAsync, because EF Core relationship
                // fixup inserts newly added steps into oldWorkflow.Steps immediately.
                var existingById = oldWorkflow.Steps.ToDictionary(s => s.Id);
                var requestedIds = request.WorkflowStepCommands
                    .Where(c => c.Id != Guid.Empty)
                    .Select(c => c.Id)
                    .ToHashSet();

                foreach (var step in oldWorkflow.Steps.Where(s => !requestedIds.Contains(s.Id)).ToList())
                {
                    _unitOfWork.Repository<WorkflowStep>().Delete(step);
                }

                foreach (var item in request.WorkflowStepCommands)
                {
                    if (item.Id != Guid.Empty && existingById.TryGetValue(item.Id, out var stepToUpdate))
                    {
                        stepToUpdate.Order = item.Order;
                        stepToUpdate.TargetType = item.TargetType;
                        stepToUpdate.RoleId = item.RoleId;
                        stepToUpdate.DepartmentId = item.DepartmentId;
                        stepToUpdate.UserId = item.UserId;
                    }
                    else
                    {
                        var step = new WorkflowStep
                        {
                            Id = item.Id != Guid.Empty ? item.Id : Guid.NewGuid(),
                            WorkflowId = request.Id,
                            Order = item.Order,
                            TargetType = item.TargetType,
                            DepartmentId = item.DepartmentId,
                            RoleId = item.RoleId,
                            UserId = item.UserId
                        };

                        await _unitOfWork.Repository<WorkflowStep>().AddAsync(step, cancellationToken);
                    }
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await trans.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
