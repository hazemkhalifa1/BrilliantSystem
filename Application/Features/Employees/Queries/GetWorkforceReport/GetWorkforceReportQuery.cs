using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetWorkforceReport
{
    public record WorkforceReportEmployeeDto
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int ContractType { get; set; }
        public DateTime HiringDate { get; set; }

        /// <summary>For leavers: current status (Inactive/Terminated).</summary>
        public int Status { get; set; }

        /// <summary>Proxy date used to place a leaver in the period (UpdatedAt, else CreatedAt).</summary>
        public DateTime LastUpdated { get; set; }

        public EmployeeStatus StatusEnum => (EmployeeStatus)Status;
    }

    public record WorkforceReportDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Terminated { get; set; }
        public int NewHires { get; set; }
        public int Left { get; set; }
    }

    public record WorkforceReportDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Terminated { get; set; }

        /// <summary>Employees hired inside the period.</summary>
        public int NewHires { get; set; }

        /// <summary>Employees not Active anymore, dated inside the period by their last update (proxy).</summary>
        public int Left { get; set; }

        public List<WorkforceReportDepartmentDto> Departments { get; set; } = new();
        public List<WorkforceReportEmployeeDto> NewHireRows { get; set; } = new();
        public List<WorkforceReportEmployeeDto> LeftRows { get; set; } = new();
    }

    public record GetWorkforceReportQuery(DateOnly? From, DateOnly? To) : IQuery<WorkforceReportDto>;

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
                .Query()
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
