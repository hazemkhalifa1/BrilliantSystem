using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Projects.Queries.GetProjectNames
{
    public class GetProjectNamesQueryHandler : IQueryHandler<GetProjectNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetProjectNamesQuery request, CancellationToken cancellationToken)
        {
            var projectNames = await _unitOfWork.Repository<Project>()
                .Query()
                .OrderBy(p => p.Name)
                .Select(p => new ItemNameDto
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToListAsync(cancellationToken);

            return projectNames;
        }
    }
}
