using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypesNames
{
    public record GetHiringDocTypesNamesQuery : IQuery<List<ItemNameDto>>;
    public class GetHiringDocTypesNamesQueryHandler : IQueryHandler<GetHiringDocTypesNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetHiringDocTypesNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetHiringDocTypesNamesQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Repository<HiringDocType>()
            .Query()
            .Select(x => new ItemNameDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync(cancellationToken);
    }
}
