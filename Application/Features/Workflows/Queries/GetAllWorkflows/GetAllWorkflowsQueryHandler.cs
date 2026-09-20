using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Workflows.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetAllWorkflows
{
    public class GetAllWorkflowsQueryHandler : IQueryHandler<GetAllWorkflowsQuery, PagedResult<WorkflowDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllWorkflowsQueryHandler> _logger;

        public GetAllWorkflowsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllWorkflowsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<WorkflowDto>> Handle(GetAllWorkflowsQuery request, CancellationToken cancellationToken)
        {

            var query = _unitOfWork.Repository<Workflow>().Query();
            if (request.Search is not null)
            {
                query = query.Where(w => w.Name.Contains(request.Search));
            }

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(w => w.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(WorkflowDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<WorkflowDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }
    }
}
