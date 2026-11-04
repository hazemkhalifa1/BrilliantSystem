using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsNames
{
    public record GetDepartmentsNamesQuery : IQuery<List<ItemNameDto>>;
    public class GetDepartmentsNamesQueryHandler : IQueryHandler<GetDepartmentsNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDepartmentsNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<ItemNameDto>> Handle(GetDepartmentsNamesQuery request, CancellationToken cancellationToken)
        {
            var departments = await _unitOfWork.Repository<Department>()
                .Query()
                .Select(d => new ItemNameDto { Id = d.Id, Name = d.Name })
                .ToListAsync(cancellationToken);
            return departments;
        }
    }
}
