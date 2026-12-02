using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAttendanceReport
{
    public record GetAttendanceReportQuery(DateOnly? From, DateOnly? To, int? status = null) : IQuery<AttendanceReportDto>;

    public class GetAttendanceReportQueryHandler : IQueryHandler<GetAttendanceReportQuery, AttendanceReportDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAttendanceReportQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AttendanceReportDto> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
        {
            var to = request.To ?? DateOnly.FromDateTime(DateTime.Today);
            var from = request.From ?? to.AddDays(-29);

            // Minimal projection; grouped in memory like the existing code style.
            var logs = await _unitOfWork.Repository<DailyAttendanceLog>()
                .Query()
                .Where(l => l.Date >= from && l.Date <= to)
                .Select(l => new { l.EmployeeId, l.Date, l.Status, l.TotalLate })
                .ToListAsync(cancellationToken);

            var empQuery = _unitOfWork.Repository<Employee>().Query();
            if (request.status.HasValue && request.status.Value >= 0)
            {
                var targetStatus = (EmployeeStatus)request.status.Value;
                empQuery = empQuery.Where(e => e.Status == targetStatus);
            }

            var employees = await empQuery
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeCode,
                    e.Name,
                    e.Status,
                    e.HiringDate,
                    DepartmentName = e.Department.Name
                })
                .ToListAsync(cancellationToken);

            var leaveDays = await _unitOfWork.Repository<LeaveRecord>()
                .Query()
                // record overlaps the period when its range [LeaveDate..ToDate] touches it
                .Where(x => x.LeaveDate <= to && x.ToDate >= from)
                .Select(x => new { x.EmployeeId, x.LeaveDate, x.ToDate, x.Days })
                .ToListAsync(cancellationToken);

            var capturedDays = logs.Select(l => l.Date).Distinct().Count();
            var capturedDayDates = logs.Select(l => l.Date).Distinct().ToList();

            var rows = new List<AttendanceReportRowDto>();
            foreach (var e in employees)
            {
                var empLogs = logs.Where(l => l.EmployeeId == e.Id).ToList();
                var loggedDays = empLogs.Select(l => l.Date).Distinct().Count();
                var dayStatuses = empLogs
                    .GroupBy(l => l.Date)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.Status).Distinct().ToList());

                var hireDate = DateOnly.FromDateTime(e.HiringDate);
                var row = new AttendanceReportRowDto
                {
                    EmployeeId = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.Name,
                    DepartmentName = e.DepartmentName,
                    EmployeeStatus = (int)e.Status,
                    HiringDate = e.HiringDate,
                    DaysLogged = loggedDays,
                    PresentDays = dayStatuses.Count(d => d.Value.Any(s => s != AttendanceDailyStatus.Absent)),
                    LateArrivalDays = empLogs.Count(l => l.TotalLate > TimeSpan.Zero),
                    LateMinutes = empLogs.Sum(l => (int)l.TotalLate.TotalMinutes),
                    EarlyLeaveDays = dayStatuses.Count(d =>
                        d.Value.Any(s => s == AttendanceDailyStatus.EarlyLeave || s == AttendanceDailyStatus.LateAndEarlyLeave)),
                    AbsentMarkedDays = empLogs.Count(l => l.Status == AttendanceDailyStatus.Absent),
                    LeaveDays = leaveDays.Where(x => x.EmployeeId == e.Id).Sum(x => x.Days)
                };

                // "no punch" absences: captured days (days with any logs at all)
                // since the hire date the employee has neither a log nor an Absent mark for.
                var expectedDays = capturedDayDates.Count(d => d >= hireDate);
                row.AbsentNoLogDays = Math.Max(0, expectedDays - loggedDays - row.AbsentMarkedDays);

                rows.Add(row);
            }

            // worst attendance first, then by name
            rows = rows
                .OrderByDescending(r => r.AbsentNoLogDays + r.AbsentMarkedDays)
                .ThenBy(r => r.EmployeeName)
                .ToList();

            // per-day people counts for the daily chart
            var employeeIdSet = employees.Select(e => e.Id).ToHashSet();
            var dayGroups = logs.GroupBy(l => l.Date).OrderBy(g => g.Key).ToList();
            var days = dayGroups.Select(g =>
            {
                var date = g.Key;
                var eligible = employees
                    .Where(e => DateOnly.FromDateTime(e.HiringDate) <= date)
                    .ToList();

                var dayEmps = g
                    .Where(l => l.EmployeeId != null && employeeIdSet.Contains(l.EmployeeId.Value))
                    .Select(l => l.EmployeeId!.Value)
                    .Distinct()
                    .ToList();

                var presentSet = dayEmps
                    .Where(id => g.Where(l => l.EmployeeId == id).Any(l => l.Status != AttendanceDailyStatus.Absent))
                    .ToHashSet();

                var vacationSet = leaveDays
                    .Where(x => x.LeaveDate <= date && x.ToDate >= date && employeeIdSet.Contains(x.EmployeeId))
                    .Select(x => x.EmployeeId)
                    .ToHashSet();

                var presentNames = eligible
                    .Where(e => presentSet.Contains(e.Id))
                    .OrderBy(e => e.Name)
                    .Select(e => e.Name)
                    .ToList();

                var vacationNames = eligible
                    .Where(e => vacationSet.Contains(e.Id))
                    .OrderBy(e => e.Name)
                    .Select(e => e.Name)
                    .ToList();

                var absentNames = eligible
                    .Where(e => !presentSet.Contains(e.Id) && !vacationSet.Contains(e.Id))
                    .OrderBy(e => e.Name)
                    .Select(e => e.Name)
                    .ToList();

                var late = dayEmps.Count(id => g.Any(l => l.EmployeeId == id && l.TotalLate > TimeSpan.Zero));

                return new AttendanceReportDayDto
                {
                    Date = date,
                    Present = presentNames.Count,
                    Absent = absentNames.Count,
                    Vacation = vacationNames.Count,
                    Late = late,
                    PresentNames = presentNames,
                    AbsentNames = absentNames,
                    VacationNames = vacationNames
                };
            }).ToList();

            return new AttendanceReportDto
            {
                From = from,
                To = to,
                CapturedDays = capturedDays,
                Days = days,
                Rows = rows,
                TotalPresent = rows.Sum(r => r.PresentDays),
                TotalLateArrivalDays = rows.Sum(r => r.LateArrivalDays),
                TotalEarlyLeaveDays = rows.Sum(r => r.EarlyLeaveDays),
                TotalAbsentNoLogDays = rows.Sum(r => r.AbsentNoLogDays),
                TotalAbsentMarkedDays = rows.Sum(r => r.AbsentMarkedDays),
                TotalLeaveDays = rows.Sum(r => r.LeaveDays)
            };
        }
    }
}
