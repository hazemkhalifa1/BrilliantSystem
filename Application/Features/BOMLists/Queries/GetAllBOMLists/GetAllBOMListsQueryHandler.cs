using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetAllBOMLists
{
    public class GetAllBOMListsQueryHandler : IQueryHandler<GetAllBOMListsQuery, List<BOMListDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllBOMListsQueryHandler> _logger;

        public GetAllBOMListsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllBOMListsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<BOMListDto>> Handle(GetAllBOMListsQuery request, CancellationToken cancellationToken)
        {
            var bomLists = await _unitOfWork.Repository<BOMList>()
                .Query(b => b.FinalProduct.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(BOMListDto.ToDto)
                .ToListAsync(cancellationToken);

            return bomLists;
        }
    }
}
