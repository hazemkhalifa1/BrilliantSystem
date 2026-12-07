using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Sectors.DTOs;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Sectors.Queries.GetAllSectors
{
    public class GetAllSectorsQueryHandler : IQueryHandler<GetAllSectorsQuery, PagedResult<SectorDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllSectorsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<SectorDto>> Handle(GetAllSectorsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Sector>().Query();


            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(c => c.Name.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(SectorDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<SectorDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
