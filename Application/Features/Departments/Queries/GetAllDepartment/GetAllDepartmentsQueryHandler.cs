using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetAllDepartment
{
    public class GetAllDepartmentsQueryHandler : IQueryHandler<GetAllDepartmentsQuery, List<DepartmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public GetAllDepartmentsQueryHandler(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Department>().Query();

            if (!string.IsNullOrEmpty(request.Search))
                query.Where(d => d.Name.Contains(request.Search.Trim()));

            var departments = await query.Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(DepartmentDto.ToDto)
                .ToListAsync();

            return departments;
        }
    }
}
