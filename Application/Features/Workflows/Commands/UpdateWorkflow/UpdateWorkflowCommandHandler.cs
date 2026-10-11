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
                var oldWorkflow = await _unitOfWork.Repository<Workflow>().Query(w => w.Id == request.Id).Include(w => w.Steps).FirstOrDefaultAsync(cancellationToken);

                if (oldWorkflow is null)
                {
                    _logger.LogWarning("Workflow with Id {WorkflowId} not found.", request.Id);
                    throw new NotFoundException($"Workflow with Id {request.Id} not found.");
                }

                oldWorkflow.Name = request.Name;
                oldWorkflow.RequestType = request.RequestType;

                var stepsToDelete = oldWorkflow.Steps.Where(s => !request.WorkflowStepCommands.Any(c => c.Id == s.Id)).ToList();

                foreach (var item in stepsToDelete)
                {
                    _unitOfWork.Repository<WorkflowStep>().Delete(item);
                }

                var stepsToAdd = request.WorkflowStepCommands.Where(c => !oldWorkflow.Steps.Any(s => s.Id == c.Id)).ToList();

                foreach (var item in stepsToAdd)
                {
                    var step = new WorkflowStep
                    {
                        Id = item.Id,
                        WorkflowId = request.Id,
                        Order = item.Order,
                        TargetType = item.TargetType,
                        DepartmentId = item.DepartmentId,
                        RoleId = item.RoleId,
                        UserId = item.UserId
                    };

                    await _unitOfWork.Repository<WorkflowStep>().AddAsync(step, cancellationToken);
                }

                var stepsToUpdate = request.WorkflowStepCommands.Where(c => oldWorkflow.Steps.Any(s => s.Id == c.Id)).ToList();

                foreach (var item in stepsToUpdate)
                {
                    var stepToUpdate = oldWorkflow.Steps.Where(s => s.Id == item.Id).FirstOrDefault();
                    if (stepToUpdate is not null)
                    {
                        stepToUpdate.Order = item.Order;
                        stepToUpdate.TargetType = item.TargetType;
                        stepToUpdate.RoleId = item.RoleId;
                        stepToUpdate.DepartmentId = item.DepartmentId;
                        stepToUpdate.UserId = item.UserId;
                        _unitOfWork.Repository<WorkflowStep>().Update(stepToUpdate);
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
