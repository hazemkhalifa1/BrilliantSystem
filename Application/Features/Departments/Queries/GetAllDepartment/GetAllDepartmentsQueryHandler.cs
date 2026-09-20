using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Departments.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetAllDepartment
{
    public class GetAllDepartmentsQueryHandler : IQueryHandler<GetAllDepartmentsQuery, PagedResult<DepartmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public GetAllDepartmentsQueryHandler(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Department>().Query();

            if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(d => d.Name.Contains(request.Search.Trim()) || d.Manager != null && d.Manager.Name.Contains(request.Search.Trim()));

            var totalCount = await query.CountAsync(cancellationToken);

            var departments = await query.Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(DepartmentDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<DepartmentDto>
            {
                Items = departments,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
