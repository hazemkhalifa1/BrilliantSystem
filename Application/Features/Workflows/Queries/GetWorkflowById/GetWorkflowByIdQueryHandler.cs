using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Workflows.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowById
{
    public class GetWorkflowByIdQueryHandler : IQueryHandler<GetWorkflowByIdQuery, WorkflowDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetWorkflowByIdQueryHandler> _logger;

        public GetWorkflowByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetWorkflowByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<WorkflowDto> Handle(GetWorkflowByIdQuery request, CancellationToken cancellationToken)
        {

            var workflow = await _unitOfWork.Repository<Workflow>().Query(w => w.Id == request.Id).Select(WorkflowDto.FromEntity).FirstOrDefaultAsync(cancellationToken);

            if (workflow is null)
            {
                _logger.LogWarning("Workflow with ID {WorkflowId} not found.", request.Id);
                throw new KeyNotFoundException($"Workflow with ID {request.Id} not found.");
            }

            return workflow;
        }
    }
}
