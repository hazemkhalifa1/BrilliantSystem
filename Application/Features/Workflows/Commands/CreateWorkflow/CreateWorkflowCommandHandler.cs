using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Workflows.Commands.CreateWorkflow
{
    public class CreateWorkflowCommandHandler : ICommandHandler<CreateWorkflowCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateWorkflowCommandHandler> _logger;

        public CreateWorkflowCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateWorkflowCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateWorkflowCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = new Workflow
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    RequestType = request.RequestType
                };

                foreach (var command in request.WorkflowStepCommands)
                {
                    workflow.Steps.Add(new WorkflowStep
                    {
                        Id = Guid.NewGuid(),
                        WorkflowId = workflow.Id,
                        Order = command.Order,
                        TargetType = command.TargetType,
                        DepartmentId = command.DepartmentId,
                        RoleId = command.RoleId,
                        UserId = command.UserId
                    });
                }

                await _unitOfWork.Repository<Workflow>().AddAsync(workflow, cancellationToken);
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