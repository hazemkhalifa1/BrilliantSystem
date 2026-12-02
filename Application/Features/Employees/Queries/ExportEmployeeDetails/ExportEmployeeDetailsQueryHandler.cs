using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails
{
    public class ExportEmployeeDetailsQueryHandler : IQueryHandler<ExportEmployeeDetailsQuery, EmployeeDetailsExportDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExportEmployeeDetailsQueryHandler> _logger;

        public ExportEmployeeDetailsQueryHandler(IUnitOfWork unitOfWork, ILogger<ExportEmployeeDetailsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeDetailsExportDto> Handle(ExportEmployeeDetailsQuery request, CancellationToken cancellationToken)
        {
            var from = request.From ?? DateOnly.MinValue;
            var to = request.To ?? DateOnly.MaxValue;

            var employee = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .AsNoTracking()
                .Select(EmployeeDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null)
            {
                _logger.LogWarning("Employee with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Employee Not Found");
            }

            var shift = await _unitOfWork.Repository<Shift>()
                .GetByIdAsync(employee.ShiftId);

            // Guard against names imported with embedded line breaks.
            employee.NormalizeText();

            var dailyLogs = await _unitOfWork.Repository<DailyAttendanceLog>()
                .GetAsync(d => d.EmployeeId == request.Id && d.Date >= from && d.Date <= to, cancellationToken);

            // Overtime mirrors GetEmployeeByIdQueryHandler: time spent past the shift end.
            var totalOvertime = shift is null
                ? TimeSpan.Zero
                : dailyLogs
                    .Where(d => d.TimeOut.HasValue)
                    .Select(d => TimeOnly.FromDateTime(d.TimeOut!.Value) > shift.End
                        ? TimeOnly.FromDateTime(d.TimeOut.Value) - shift.End
                        : TimeSpan.Zero)
                    .Aggregate(TimeSpan.Zero, (acc, t) => acc + t);

            // Leaves overlapping the period — same overlap rule used by the attendance report.
            var leaveRows = await _unitOfWork.Repository<LeaveRecord>()
                .Query(lr => lr.EmployeeId == request.Id && lr.LeaveDate <= to && lr.ToDate >= from)
                .AsNoTracking()
                .OrderByDescending(lr => lr.LeaveDate)
                .Select(lr => new
                {
                    lr.LeaveDate,
                    lr.ToDate,
                    lr.Reason,
                    lr.Days,
                    Status = lr.Request == null ? RequestStatus.Approved : lr.Request.Status,
                    lr.Notes
                })
                .ToListAsync(cancellationToken);

            // [Display] attributes cannot be translated to SQL, so the reason
            // name is resolved in memory after the rows are materialised.
            var leaves = leaveRows
                .Select(lr => new EmployeeDetailsExportDto.LeaveRow
                {
                    LeaveDate = lr.LeaveDate,
                    ToDate = lr.ToDate,
                    Reason = DisplayName(lr.Reason),
                    Days = lr.Days,
                    Status = lr.Status.ToString(),
                    Notes = lr.Notes
                })
                .ToList();

            var permits = await _unitOfWork.Repository<ExitPermit>()
                .Query(ep => ep.EmployeeId == request.Id && ep.ExitPermitDate >= from && ep.ExitPermitDate <= to)
                .AsNoTracking()
                .OrderByDescending(ep => ep.ExitPermitDate)
                .Select(ep => new EmployeeDetailsExportDto.PermitRow
                {
                    Date = ep.ExitPermitDate,
                    Type = ep.Type.ToString(),
                    Hours = ep.Houers,
                    Status = ep.Status.ToString(),
                    Notes = ep.Notes
                })
                .ToListAsync(cancellationToken);

            return new EmployeeDetailsExportDto
            {
                Id = employee.Id,
                Name = employee.Name,
                EmployeeCode = employee.EmployeeCode,
                TitleSpec = employee.TitleSpec,
                DepartmentName = employee.DepartmentName,
                Level = employee.Level,
                ContractType = employee.ContractType,
                Status = employee.Status,
                Email = employee.Email,
                PersonalPhoneNumber = employee.PersonalPhoneNumber,
                CompanyPhoneNumber = employee.CompanyPhoneNumber,
                ShiftName = employee.ShiftName,
                RenewContractDate = employee.RenewContractDate,
                HiringDocTypeName = employee.HiringDocTypeName,
                HiringDate = employee.HiringDate,
                Birthday = employee.Birthday,
                Age = employee.Age,
                Salary = employee.Salary,
                AnnualBalance = employee.AnnualBalance,
                Imprest = employee.Imprest,
                SocialInsurance = employee.SocialInsurance,
                MedicalGovInsurance = employee.MedicalGovInsurance,
                IsDisability = employee.IsDisability,
                TotalAttendance = dailyLogs.Count,
                TotalLate = dailyLogs.Where(d => d.TotalLate != TimeSpan.Zero).Aggregate(TimeSpan.Zero, (acc, t) => acc + t.TotalLate),
                TotalOvertime = totalOvertime,
                From = from,
                To = to,
                Leaves = leaves,
                Permits = permits,
                Logs = dailyLogs
                    .OrderByDescending(d => d.Date)
                    .Select(d => new EmployeeDetailsExportDto.LogRow
                    {
                        Date = d.Date,
                        TimeIn = d.TimeIn,
                        TimeOut = d.TimeOut,
                        Late = d.TotalLate,
                        Overtime = d.TotalOvertime,
                        Status = d.Status.ToString(),
                        Notes = d.Notes
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// Reads the [Display(Name = ...)] of an enum member; falls back to the
        /// member name when no attribute is present.
        /// </summary>
        private static string DisplayName(LeaveReason reason) =>
            typeof(LeaveReason).GetMember(reason.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? reason.ToString();
    }
}
