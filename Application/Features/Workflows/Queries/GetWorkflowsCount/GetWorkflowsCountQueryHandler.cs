using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Workflows.Queries.GetWorkflowsCount
{
    public record GetWorkflowsCountQuery : IQuery<int>;
    internal class GetWorkflowsCountQueryHandler : IQueryHandler<GetWorkflowsCountQuery, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWorkflowsCountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(GetWorkflowsCountQuery request, CancellationToken cancellationToken)
         => await _unitOfWork.Repository<Workflow>().GetCountAsync(cancellationToken: cancellationToken);
    }
}
