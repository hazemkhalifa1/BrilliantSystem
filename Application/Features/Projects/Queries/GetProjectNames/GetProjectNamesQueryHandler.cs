using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Projects.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Projects.Queries.GetProjectNames
{
    public class GetProjectNamesQueryHandler : IQueryHandler<GetProjectNamesQuery, List<ProjectNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProjectNameDto>> Handle(GetProjectNamesQuery request, CancellationToken cancellationToken)
        {
            var projectNames = await _unitOfWork.Repository<Project>()
                .Query()
                .OrderBy(p => p.Name)
                .Select(p => new ProjectNameDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    ProjectNum = p.ProjectNum
                })
                .ToListAsync(cancellationToken);

            return projectNames;
        }
    }
}
