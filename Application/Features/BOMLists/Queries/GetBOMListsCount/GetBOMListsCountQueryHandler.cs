using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListsCount
{
    public record GetBOMListsCountQuery : IQuery<int>;
    internal class GetBOMListsCountQueryHandler : IQueryHandler<GetBOMListsCountQuery, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetBOMListsCountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(GetBOMListsCountQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Repository<BOMList>().GetCountAsync(cancellationToken: cancellationToken);
    }
}
