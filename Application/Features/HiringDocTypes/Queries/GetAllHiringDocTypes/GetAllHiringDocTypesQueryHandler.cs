using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetAllHiringDocTypes
{
    public class GetAllHiringDocTypesQueryHandler : IQueryHandler<GetAllHiringDocTypesQuery, List<HiringDocTypeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllHiringDocTypesQueryHandler> _logger;

        public GetAllHiringDocTypesQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllHiringDocTypesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<HiringDocTypeDto>> Handle(GetAllHiringDocTypesQuery request, CancellationToken cancellationToken)
        {
            var hiringDocTypes = await _unitOfWork.Repository<HiringDocType>()
                .Query(h => h.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(HiringDocTypeDto.ToDto)
                .ToListAsync(cancellationToken);

            return hiringDocTypes;
        }
    }
}
