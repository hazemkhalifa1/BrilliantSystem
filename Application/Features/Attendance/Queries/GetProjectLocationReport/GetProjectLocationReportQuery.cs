using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetProjectLocationReport
{
    public record GetProjectLocationReportQuery(DateOnly? From, DateOnly? To) : IQuery<ProjectLocationReportDto>;

    public class GetProjectLocationReportQueryHandler : IQueryHandler<GetProjectLocationReportQuery, ProjectLocationReportDto>
    {
        public const string UnspecifiedLocation = "Unspecified";
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectLocationReportQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProjectLocationReportDto> Handle(GetProjectLocationReportQuery request, CancellationToken cancellationToken)
        {
            var to = request.To ?? DateOnly.FromDateTime(DateTime.Today);
            var from = request.From ?? to.AddDays(-29);

            var employees = await _unitOfWork.Repository<Employee>()
                .Query()
                .AsNoTracking()
                .Where(e => e.EmployeeType == EmployeeType.Projects && e.Status == EmployeeStatus.Active)
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeCode,
                    e.Name,
                    DepartmentName = e.Department.Name
                })
                .ToListAsync(cancellationToken);

            var employeeIds = employees.Select(e => e.Id).ToHashSet();
            var employeeByCode = employees
                .GroupBy(e => e.EmployeeCode)
                .ToDictionary(g => g.Key, g => g.First().Id);
            var employeeCodes = employeeByCode.Keys.ToHashSet();

            var rawLogs = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query()
                .AsNoTracking()
                .Where(l => l.Date >= from && l.Date <= to &&
                    ((l.EmployeeId != null && employeeIds.Contains(l.EmployeeId.Value)) ||
                     employeeCodes.Contains(l.EmployeeCode)))
                .Select(l => new
                {
                    l.EmployeeId,
                    l.EmployeeCode,
                    l.Date,
                    l.TimeIn,
                    l.TimeOut,
                    l.Notes,
                    l.Status
                })
                .ToListAsync(cancellationToken);

            // Resolve canonical location display name (case-insensitive)
            var canonicalLocations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string ResolveLocation(string? notes)
            {
                var trimmed = string.IsNullOrWhiteSpace(notes) ? UnspecifiedLocation : notes.Trim();
                if (!canonicalLocations.TryGetValue(trimmed, out var canonical))
                {
                    canonical = trimmed;
                    canonicalLocations[trimmed] = canonical;
                }
                return canonical;
            }

            var resolvedLogs = rawLogs
                .Where(l => !IsIgnoredNote(l.Notes))
                .Select(l =>
                {
                    var empId = l.EmployeeId.HasValue && employeeIds.Contains(l.EmployeeId.Value)
                        ? l.EmployeeId.Value
                        : employeeByCode.GetValueOrDefault(l.EmployeeCode);
                    var hours = ComputeHours(l.TimeIn, l.TimeOut);
                    var location = ResolveLocation(l.Notes);
                    return new { EmployeeId = empId, l.Date, Hours = hours, Location = location, l.Status };
                })
                .Where(l => l.EmployeeId != Guid.Empty && (l.Hours > 0 || l.Location != UnspecifiedLocation))
                .ToList();

            var capturedDays = resolvedLogs.Select(l => l.Date).Distinct().Count();

            var rows = new List<ProjectLocationEmployeeRowDto>(employees.Count);
            foreach (var e in employees)
            {
                var empLogs = resolvedLogs.Where(l => l.EmployeeId == e.Id).ToList();
                var locGroups = empLogs
                    .GroupBy(l => l.Location, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new ProjectLocationHoursDto
                    {
                        Location = g.First().Location,
                        Hours = Math.Round(g.Sum(x => x.Hours), 2),
                        Days = g.Select(x => x.Date).Distinct().Count()
                    })
                    .OrderByDescending(x => x.Hours)
                    .ThenBy(x => x.Location, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                rows.Add(new ProjectLocationEmployeeRowDto
                {
                    EmployeeId = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.Name,
                    DepartmentName = e.DepartmentName,
                    TotalHours = Math.Round(locGroups.Sum(x => x.Hours), 2),
                    DaysLogged = empLogs.Select(l => l.Date).Distinct().Count(),
                    Locations = locGroups
                });
            }

            rows = rows
                .OrderByDescending(r => r.TotalHours)
                .ThenBy(r => r.EmployeeName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var locationSummaries = resolvedLogs
                .GroupBy(l => l.Location, StringComparer.OrdinalIgnoreCase)
                .Select(g => new ProjectLocationSummaryDto
                {
                    Location = g.First().Location,
                    TotalHours = Math.Round(g.Sum(x => x.Hours), 2),
                    EmployeeCount = g.Select(x => x.EmployeeId).Distinct().Count(),
                    DaysCount = g.Select(x => (x.EmployeeId, x.Date)).Distinct().Count()
                })
                .OrderByDescending(x => x.TotalHours)
                .ThenBy(x => x.Location, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new ProjectLocationReportDto
            {
                From = from,
                To = to,
                CapturedDays = capturedDays,
                TotalEmployees = rows.Count,
                TotalLocations = locationSummaries.Count,
                TotalHours = Math.Round(rows.Sum(r => r.TotalHours), 2),
                Locations = locationSummaries,
                Rows = rows
            };
        }

        private static readonly string[] IgnoredNotePatterns =
        [
            "Auto-generated from ZKTeco logs",
            "Out Limit",
            "In Limit"
        ];

        private static bool IsIgnoredNote(string? notes) =>
            !string.IsNullOrWhiteSpace(notes) &&
            IgnoredNotePatterns.Any(p => notes.Contains(p, StringComparison.OrdinalIgnoreCase));

        private static double ComputeHours(TimeOnly? timeIn, TimeOnly? timeOut)
        {
            if (!timeIn.HasValue || !timeOut.HasValue)
                return 0;

            var start = timeIn.Value.ToTimeSpan();
            var end = timeOut.Value.ToTimeSpan();
            if (end < start)
                end += TimeSpan.FromDays(1);

            return (end - start).TotalHours;
        }
    }
}
