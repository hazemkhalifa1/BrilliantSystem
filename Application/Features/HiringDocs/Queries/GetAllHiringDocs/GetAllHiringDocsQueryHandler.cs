using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetAllHiringDocs
{
    public class GetAllHiringDocsQueryHandler : IQueryHandler<GetAllHiringDocsQuery, List<HiringDocDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllHiringDocsQueryHandler> _logger;

        public GetAllHiringDocsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllHiringDocsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<HiringDocDto>> Handle(GetAllHiringDocsQuery request, CancellationToken cancellationToken)
        {
            var hiringDocs = await _unitOfWork.Repository<HiringDoc>()
                .Query(h => h.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(HiringDocDto.ToDto)
                .ToListAsync(cancellationToken);

            return hiringDocs;
        }
    }
}
