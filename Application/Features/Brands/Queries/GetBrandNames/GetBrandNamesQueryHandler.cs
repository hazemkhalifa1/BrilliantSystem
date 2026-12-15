using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetBrandNames
{
    public class GetBrandNamesQueryHandler : IQueryHandler<GetBrandNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetBrandNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetBrandNamesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Brand>().Query();

            if (request.SectorId.HasValue && request.SectorId.Value != Guid.Empty)
            {
                var sectorId = request.SectorId.Value;
                query = query.Where(b => b.Categories.Any(c => c.Sectors.Any(s => s.Id == sectorId)));
            }

            return await query
                .OrderBy(b => b.Name)
                .Select(b => new ItemNameDto
                {
                    Id = b.Id,
                    Name = b.Name
                })
                .ToListAsync(cancellationToken);
        }
    }
}
