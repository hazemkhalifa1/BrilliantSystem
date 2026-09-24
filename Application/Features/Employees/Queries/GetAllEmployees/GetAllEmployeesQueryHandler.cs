using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public class GetAllEmployeesQueryHandler : IQueryHandler<GetAllEmployeesQuery, PagedResult<EmployeeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllEmployeesQueryHandler> _logger;

        public GetAllEmployeesQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllEmployeesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Employee>()
                                   .Query(e => (request.Search == null || e.Name.Contains(request.Search) ||
                                          e.CompanyPhoneNumber.Contains(request.Search) ||
                                          e.PersonalPhoneNumber.Contains(request.Search))
                                       && (!request.DepartmentId.HasValue || e.DepartmentId == request.DepartmentId.Value))
                                   .OrderBy(e => e.EmployeeCode.Length)
                                   .ThenBy(e => e.EmployeeCode)
                                   .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(EmployeeDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<EmployeeDto>
            {
                Items = employees,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
