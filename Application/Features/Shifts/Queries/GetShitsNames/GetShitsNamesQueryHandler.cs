using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetShitsNames
{
    public record GetShitsNamesQuery : IQuery<List<ItemNameDto>>;
    public class GetShitsNamesQueryHandler : IQueryHandler<GetShitsNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetShitsNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetShitsNamesQuery request, CancellationToken cancellationToken)
            => await _unitOfWork.Repository<Shift>()
            .Query()
            .Select(s => new ItemNameDto
            {
                Id = s.Id,
                Name = s.Name,
            }).ToListAsync(cancellationToken);
    }
}
