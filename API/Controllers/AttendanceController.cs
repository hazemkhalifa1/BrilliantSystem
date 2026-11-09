using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Commands.EditDailyLogById;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Application.Features.Attendance.Queries.GetDailyLogs;
using BrilliantSystem.Application.Features.Attendance.Queries.GetTodayAttendance;
using BrilliantSystem.Application.Features.Attendance.Queries.GetAttendanceReport;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{

    public class AttendanceController : BaseAPIController
    {
        [HttpGet("GetDailyLogs")]
        [Authorize(Policy = Permissions.Attendance.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DalyAttendanceLogDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDailyLogs(
            int page = 1,
            int pageSize = 20,
            string? employeeCode = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null)
        {
            var query = new GetDailyLogsQuery
            {
                Page = page,
                PageSize = pageSize,
                EmployeeCode = employeeCode,
                FromDate = fromDate,
                ToDate = toDate
            };
            var result = await Mediator.Send(query);
            return Ok(ApiResponse<PagedResult<DalyAttendanceLogDto>>.SuccessResult(result));
        }

        [HttpGet("GetToday")]
        [Authorize(Policy = Permissions.Attendance.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DalyAttendanceLogDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetToday(
            int page = 1,
            int pageSize = 20)
        {
            var query = new GetTodayAttendanceQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await Mediator.Send(query);
            return Ok(ApiResponse<PagedResult<DalyAttendanceLogDto>>.SuccessResult(result));
        }

        [HttpPut("EditDailyLog")]
        [Authorize(Policy = Permissions.Attendance.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> EditDailyLog(EditDailyLogByIdCommand command)
        {
            var result = await Mediator.Send(command);
            return Ok(ApiResponse<bool>.SuccessResult(result));
        }

        [HttpGet("report")]
        [Authorize(Policy = Permissions.Attendance.View)]
        [ProducesResponseType(typeof(ApiResponse<AttendanceReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReport(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetAttendanceReportQuery(from, to), cancellationToken);
            return Ok(ApiResponse<AttendanceReportDto>.SuccessResult(result));
        }

        [HttpGet("report/export")]
        [Authorize(Policy = Permissions.Attendance.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportReport(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var report = await Mediator.Send(new GetAttendanceReportQuery(from, to), cancellationToken);

            const int lastCol = 12;
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Attendance Report");

            ws.Range(1, 1, 1, lastCol).Merge();
            ws.Cell(1, 1).Value = $"ATTENDANCE REPORT {report.From:yyyy-MM-dd} -> {report.To:yyyy-MM-dd} (CAPTURED DAYS: {report.CapturedDays})";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 1, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            var headers = new List<string> { "NO.", "NAME", "DEPT", "CODE", "LOGGED", "PRESENT", "LATE DAY", "LATE TIME", "EARLY LEAVE", "NO LOG", "ABSENT", "LEAVE" };
            for (var c = 0; c < headers.Count; c++)
            {
                var cell = ws.Cell(2, c + 1);
                cell.Value = headers[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            var r = 3;
            for (var i = 0; i < report.Rows.Count; i++)
            {
                var e = report.Rows[i];
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = e.EmployeeName;
                ws.Cell(r, 3).Value = e.DepartmentName;
                ws.Cell(r, 4).Value = e.EmployeeCode;
                ws.Cell(r, 5).Value = e.DaysLogged;
                ws.Cell(r, 6).Value = e.PresentDays;
                ws.Cell(r, 7).Value = e.LateArrivalDays;
                ws.Cell(r, 8).Value = e.LateMinutes == 0 ? "-" : $"{e.LateMinutes / 60}h {e.LateMinutes % 60}m";
                ws.Cell(r, 9).Value = e.EarlyLeaveDays;
                ws.Cell(r, 10).Value = e.AbsentNoLogDays;
                ws.Cell(r, 11).Value = e.AbsentMarkedDays;
                ws.Cell(r, 12).Value = e.LeaveDays;
                ws.Range(r, 1, r, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 12).Style.NumberFormat.Format = "0.##";
                ws.Range(r, 1, r, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            // totals row mirrors the on-screen cards
            ws.Cell(r, 1).Value = "Σ";
            ws.Cell(r, 2).Value = "TOTALS";
            ws.Cell(r, 5).Value = report.CapturedDays;
            ws.Cell(r, 6).Value = report.TotalPresent;
            ws.Cell(r, 7).Value = report.TotalLateArrivalDays;
            ws.Cell(r, 9).Value = report.TotalEarlyLeaveDays;
            ws.Cell(r, 10).Value = report.TotalAbsentNoLogDays;
            ws.Cell(r, 11).Value = report.TotalAbsentMarkedDays;
            ws.Cell(r, 12).Value = report.TotalLeaveDays;
            ws.Range(r, 1, r, lastCol).Style.Font.Bold = true;
            ws.Range(r, 1, r, lastCol).Style.Fill.BackgroundColor = XLColor.FromArgb(200, 200, 200);
            ws.Range(r, 1, r, lastCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(r, 1, r, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(r, 1, r, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            ws.Column(1).Width = 8;    // NO.
            ws.Column(2).Width = 38;   // NAME
            ws.Column(3).Width = 26;   // DEPT
            ws.Column(4).Width = 14;   // CODE
            ws.Column(5).Width = 11;   // LOGGED
            ws.Column(6).Width = 11;   // PRESENT
            ws.Column(7).Width = 11;   // LATE DAY
            ws.Column(8).Width = 12;   // LATE TIME
            ws.Column(9).Width = 11;   // EARLY LEAVE
            ws.Column(10).Width = 11;  // NO LOG
            ws.Column(11).Width = 11;  // ABSENT
            ws.Column(12).Width = 10;  // LEAVE
            ws.Row(1).Height = 20;
            ws.SheetView.FreezeRows(2);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"AttendanceReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }
    }
}
