using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListsNames
{
    public class GetBOMListsNamesQuery : IQuery<List<ItemNameDto>>;

    public class GetBOMListsNamesQueryHandler : IQueryHandler<GetBOMListsNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetBOMListsNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetBOMListsNamesQuery request, CancellationToken cancellationToken)
        {
            var bomLists = await _unitOfWork.Repository<BOMList>().Query()
                .OrderBy(b => b.Name)
                .Select(b => new ItemNameDto { Id = b.Id, Name = b.Name })
                .ToListAsync(cancellationToken);
            return bomLists;
        }
    }
}
