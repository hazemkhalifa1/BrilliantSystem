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
            var search = request.Search?.Trim();

            var query = _unitOfWork.Repository<Employee>()
                                   .Query(e => (string.IsNullOrEmpty(search) ||
                                          e.Name.Contains(search) ||
                                          e.EmployeeCode.Contains(search) ||
                                          e.Email.Contains(search) ||
                                          e.TitleSpec.Contains(search) ||
                                          e.CompanyPhoneNumber.Contains(search) ||
                                          e.PersonalPhoneNumber.Contains(search) ||
                                          e.Department.Name.Contains(search))
                                       && (!request.DepartmentId.HasValue || e.DepartmentId == request.DepartmentId.Value)
                                       && (!request.Status.HasValue || e.Status == request.Status.Value))
                                   .OrderBy(e => e.Name)
                                   .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(e => e.LeaveRecords)
                .Select(EmployeeDto.ToDto)
                .ToListAsync(cancellationToken);

            // Legacy rows may hold pasted line breaks in the name.
            employees.ForEach(e => e.NormalizeText());

            await ApplyAttendanceAsync(employees, request, cancellationToken);

            return new PagedResult<EmployeeDto>
            {
                Items = employees,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }

        private async Task ApplyAttendanceAsync(List<EmployeeDto> employees, GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            if (employees.Count == 0) return;

            var employeeIds = employees.Select(e => e.Id).ToArray();

            var logs = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query(d => d.EmployeeId.HasValue &&
                            employeeIds.Contains(d.EmployeeId.Value) &&
                            d.Date >= request.from &&
                            (!request.to.HasValue || d.Date <= request.to.Value))
                .Select(d => new { d.EmployeeId, d.Date, d.TimeIn, d.TotalLate })
                .ToListAsync(cancellationToken);

            foreach (var employee in employees)
            {
                var employeeLogs = logs.Where(l => l.EmployeeId == employee.Id).ToList();

                employee.TotalAttendance = employeeLogs.Count;
                employee.TotalLate = employeeLogs
                    .Where(l => l.TotalLate != TimeSpan.Zero)
                    .Aggregate(TimeSpan.Zero, (acc, l) => acc + l.TotalLate);
            }
        }
    }
}
