using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetAllHiringDocs
{
    public class GetAllHiringDocsQueryHandler : IQueryHandler<GetAllHiringDocsQuery, PagedResult<HiringDocDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllHiringDocsQueryHandler> _logger;

        public GetAllHiringDocsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllHiringDocsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<HiringDocDto>> Handle(GetAllHiringDocsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<HiringDoc>()
                .Query(h => h.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var hiringDocs = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(HiringDocDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<HiringDocDto>
            {
                Items = hiringDocs,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
