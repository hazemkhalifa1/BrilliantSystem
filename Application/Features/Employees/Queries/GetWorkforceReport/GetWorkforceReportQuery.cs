using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetWorkforceReport
{

    public record GetWorkforceReportQuery(DateOnly? From, DateOnly? To, int? status) : IQuery<WorkforceReportDto>;

    public class GetWorkforceReportQueryHandler : IQueryHandler<GetWorkforceReportQuery, WorkforceReportDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWorkforceReportQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<WorkforceReportDto> Handle(GetWorkforceReportQuery request, CancellationToken cancellationToken)
        {
            var to = request.To ?? new DateOnly(DateTime.Today.Year, DateTime.Today.Month, DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
            var from = request.From ?? new DateOnly(to.Year, 1, 1);

            var employees = await _unitOfWork.Repository<Employee>()
                .Query(e => !request.status.HasValue || e.Status == (EmployeeStatus)request.status)
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeCode,
                    e.Name,
                    e.Status,
                    e.ContractType,
                    e.HiringDate,
                    e.CreatedAt,
                    e.UpdatedAt,
                    DepartmentName = e.Department.Name
                })
                .ToListAsync(cancellationToken);

            DateTime lastUpdated(DateTime c, DateTime? u) => u ?? c;

            var report = new WorkforceReportDto
            {
                From = from,
                To = to,
                Total = employees.Count,
                Active = employees.Count(e => e.Status == EmployeeStatus.Active),
                Inactive = employees.Count(e => e.Status == EmployeeStatus.Inactive),
                Terminated = employees.Count(e => e.Status == EmployeeStatus.Terminated),
                NewHires = employees.Count(e => DateOnly.FromDateTime(e.HiringDate) >= from && DateOnly.FromDateTime(e.HiringDate) <= to)
            };

            // No dedicated leaving-date column: use the last update (or creation)
            // as the reference date when the employee became Inactive/Terminated.
            var leftEmployees = employees
                .Where(e => e.Status != EmployeeStatus.Active)
                .Select(e => new { e, When = DateOnly.FromDateTime(lastUpdated(e.CreatedAt, e.UpdatedAt)) })
                .Where(x => x.When >= from && x.When <= to)
                .ToList();
            report.Left = leftEmployees.Count;

            // headcount by period: months — rolled up to years when the span is long.
            // Headcount = everyone hired on/before the period end; leavers start
            // counting from their last-update (proxy) date.
            int hiredUntil(DateOnly d) => employees.Count(e => DateOnly.FromDateTime(e.HiringDate) <= d);
            int leftUntil(DateOnly d) => employees.Count(e =>
                e.Status != EmployeeStatus.Active && DateOnly.FromDateTime(lastUpdated(e.CreatedAt, e.UpdatedAt)) <= d);

            var monthSpan = (to.Year - from.Year) * 12 + (to.Month - from.Month) + 1;
            List<WorkforceReportPeriodDto> periods = new();
            if (monthSpan <= 14)
            {
                for (var m = new DateOnly(from.Year, from.Month, 1); m <= to; m = m.AddMonths(1))
                {
                    var end = new DateOnly(m.Year, m.Month, DateTime.DaysInMonth(m.Year, m.Month));
                    var hiresIn = employees.Count(e =>
                    {
                        var h = DateOnly.FromDateTime(e.HiringDate);
                        return h.Year == m.Year && h.Month == m.Month;
                    });
                    var leftIn = leftUntil(end) - leftUntil(m.AddDays(-1));
                    periods.Add(new WorkforceReportPeriodDto
                    {
                        Year = m.Year,
                        Month = m.Month,
                        Total = hiredUntil(end),
                        Active = hiredUntil(end) - leftUntil(end),
                        NewHires = hiresIn,
                        Left = leftIn
                    });
                }
            }
            else
            {
                for (var y = from.Year; y <= to.Year; y++)
                {
                    var end = y == to.Year ? to : new DateOnly(y, 12, 31);
                    var start = y == from.Year ? from : new DateOnly(y, 1, 1);
                    var hiresIn = employees.Count(e =>
                    {
                        var h = DateOnly.FromDateTime(e.HiringDate);
                        return h >= start && h <= end;
                    });
                    var leftIn = leftUntil(end) - leftUntil(start.AddDays(-1));
                    periods.Add(new WorkforceReportPeriodDto
                    {
                        Year = y,
                        Month = 0,
                        Total = hiredUntil(end),
                        Active = hiredUntil(end) - leftUntil(end),
                        NewHires = hiresIn,
                        Left = leftIn
                    });
                }
            }
            report.Periods = periods;

            report.NewHireRows = employees
                .Where(e => DateOnly.FromDateTime(e.HiringDate) >= from && DateOnly.FromDateTime(e.HiringDate) <= to)
                .OrderBy(e => e.HiringDate)
                .Select(e => new WorkforceReportEmployeeDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    Name = e.Name,
                    DepartmentName = e.DepartmentName,
                    ContractType = (int)e.ContractType,
                    HiringDate = e.HiringDate
                })
                .ToList();

            report.LeftRows = leftEmployees
                .OrderByDescending(x => x.When)
                .Select(x => new WorkforceReportEmployeeDto
                {
                    Id = x.e.Id,
                    EmployeeCode = x.e.EmployeeCode,
                    Name = x.e.Name,
                    DepartmentName = x.e.DepartmentName,
                    Status = (int)x.e.Status,
                    LastUpdated = lastUpdated(x.e.CreatedAt, x.e.UpdatedAt)
                })
                .ToList();

            report.Departments = employees
                .GroupBy(e => e.DepartmentName)
                .Select(g => new WorkforceReportDepartmentDto
                {
                    DepartmentName = g.Key,
                    Total = g.Count(),
                    Active = g.Count(e => e.Status == EmployeeStatus.Active),
                    Inactive = g.Count(e => e.Status == EmployeeStatus.Inactive),
                    Terminated = g.Count(e => e.Status == EmployeeStatus.Terminated),
                    NewHires = g.Count(e => DateOnly.FromDateTime(e.HiringDate) >= from && DateOnly.FromDateTime(e.HiringDate) <= to),
                    Left = g.Count(e => e.Status != EmployeeStatus.Active
                                       && DateOnly.FromDateTime(lastUpdated(e.CreatedAt, e.UpdatedAt)) >= from
                                       && DateOnly.FromDateTime(lastUpdated(e.CreatedAt, e.UpdatedAt)) <= to)
                })
                .OrderByDescending(d => d.Total)
                .ToList();

            return report;
        }
    }
}
