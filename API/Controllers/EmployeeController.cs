using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeesCount;
using BrilliantSystem.Application.Features.Employees.Queries.GetMissingDocForAllEmployees;
using BrilliantSystem.Application.Features.Employees.Queries.GetWorkforceReport;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class EmployeeController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(Guid id, [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeByIdQuery(id, from ?? DateOnly.MinValue, to), cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result));
        }

        [HttpGet("count")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetEmployeesCountQuery(), cancellationToken);
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<EmployeeNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<EmployeeNameDto>>>> GetNames(
            [FromQuery] string? departmentName = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeNamesByDepartmentNameQuery(departmentName), cancellationToken);
            return Ok(ApiResponse<List<EmployeeNameDto>>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeDto>>>> GetEmployees(
            [FromQuery] string? search = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllEmployeesQuery { Search = search, DepartmentId = departmentId, from = from ?? DateOnly.MinValue, to = to, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<EmployeeDto>>.SuccessResult(result));
        }

        [HttpGet("export")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> Export(
            [FromQuery] string? search = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            CancellationToken cancellationToken = default)
        {
            var employees = new List<EmployeeDto>();
            var page = 1;
            while (page <= 200)
            {
                var batch = await Mediator.Send(
                    new GetAllEmployeesQuery { Search = search, from = from ?? DateOnly.MinValue, to = to, Page = page, PageSize = 500 },
                    cancellationToken);
                employees.AddRange(batch.Items);
                if (batch.Items.Count < 500) break;
                page++;
            }
            // Same order as the on-screen table.
            employees = employees.OrderBy(e => e.Name).ToList();

            // Mirror the table: the salary column appears only for admins
            // and users holding the salaries-view permission.
            var canViewSalary = User.IsInRole("Admin") || User.HasClaim("permission", Permissions.Salaries.View);
            var lastCol = canViewSalary ? 13 : 12;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Employees");
            ws.Range(1, 1, 1, lastCol).Merge();
            ws.Cell(1, 1).Value = "EMPLOYEES";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 1, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            var headers = new List<string> { "NO.", "NAME", "TITLE", "DEPARTMENT", "CODE", "EMAIL", "PERSONAL PHONE", "COMPANY PHONE", "LEVEL", "ATTENDANCE", "LATE", "STATUS" };
            if (canViewSalary) headers.Add("SALARY");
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
            for (var i = 0; i < employees.Count; i++)
            {
                var e = employees[i];
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = e.Name;
                ws.Cell(r, 3).Value = e.TitleSpec;
                ws.Cell(r, 4).Value = e.DepartmentName;
                ws.Cell(r, 5).Value = e.EmployeeCode;
                ws.Cell(r, 6).Value = e.Email;
                ws.Cell(r, 7).Value = e.PersonalPhoneNumber;
                ws.Cell(r, 8).Value = e.CompanyPhoneNumber;
                ws.Cell(r, 9).Value = e.Level;
                ws.Cell(r, 10).Value = e.TotalAttendance;
                ws.Cell(r, 11).Value = e.TotalLate == TimeSpan.Zero ? "-" : $"{e.TotalLate.Hours}h {e.TotalLate.Minutes}m";
                ws.Cell(r, 12).Value = e.Status;

                // center everything, then give the salary its numeric look
                ws.Range(r, 1, r, lastCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                if (canViewSalary)
                {
                    ws.Cell(r, 13).Value = e.Salary;
                    ws.Cell(r, 13).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(r, 13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                ws.Range(r, 1, r, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }
            ws.Column(1).Width = 8;   // NO.
            ws.Column(2).Width = 35;  // NAME
            ws.Column(3).Width = 25;  // TITLE
            ws.Column(4).Width = 30;  // DEPARTMENT
            ws.Column(5).Width = 15;  // CODE
            ws.Column(6).Width = 30;  // EMAIL
            ws.Column(7).Width = 18;  // PERSONAL PHONE
            ws.Column(8).Width = 18;  // COMPANY PHONE
            ws.Column(9).Width = 14;  // LEVEL
            ws.Column(10).Width = 12; // ATTENDANCE
            ws.Column(11).Width = 12; // LATE
            ws.Column(12).Width = 14; // STATUS
            if (canViewSalary) ws.Column(13).Width = 15; // SALARY

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Employees_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpGet("missing-docs")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<List<EmployeeWithMissingDocs>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<EmployeeWithMissingDocs>>>> GetMissingDocs(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMissingDocForAllEmployeesQuery(), cancellationToken);
            return Ok(ApiResponse<List<EmployeeWithMissingDocs>>.SuccessResult(result));
        }

        [HttpGet("missing-docs/export")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportMissingDocs(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetMissingDocForAllEmployeesQuery(), cancellationToken);
            // Only employees actually missing docs, in the same order as the endpoint.
            var rows = result.Where(x => x.MissingDocs.Count > 0).ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Missing Docs");

            ws.Range(1, 1, 1, 3).Merge();
            ws.Cell(1, 1).Value = "MISSING DOCS";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 1, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            var headers = new List<string> { "NO.", "NAME", "MISSING DOCS" };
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
            foreach (var (e, i) in rows.Select((e, i) => (e, i)))
            {
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = e.Name;
                // one doc per line inside a merged block so reads naturally
                if (e.MissingDocs.Count == 1)
                {
                    ws.Cell(r, 3).Value = e.MissingDocs[0];
                }
                else
                {
                    ws.Cell(r, 3).Value = string.Join(Environment.NewLine, e.MissingDocs);
                    ws.Cell(r, 3).Style.Alignment.WrapText = true;
                }

                ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ws.Range(r, 1, r, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            ws.Column(1).Width = 8;   // NO.
            ws.Column(2).Width = 40;  // NAME
            ws.Column(3).Width = 50;  // MISSING DOCS
            ws.Row(1).Height = 20;
            ws.SheetView.FreezeRows(2);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MissingDocs_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Employees.Create)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create(
            [FromBody] CreateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result, "Employee created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.Update)]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(
            Guid id,
            [FromBody] UpdateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<EmployeeDto>.SuccessResult(result, "Employee updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Employees.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteEmployeeCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Employee deleted."));
        }

        [HttpGet("workforce-report")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(ApiResponse<WorkforceReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWorkforceReport(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetWorkforceReportQuery(from, to), cancellationToken);
            return Ok(ApiResponse<WorkforceReportDto>.SuccessResult(result));
        }

        [HttpGet("workforce-report/export")]
        [Authorize(Policy = Permissions.Employees.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportWorkforceReport(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var report = await Mediator.Send(new GetWorkforceReportQuery(from, to), cancellationToken);

            using var wb = new XLWorkbook();

            // sheet 1: summary + department distribution
            var ws = wb.Worksheets.Add("Workforce");
            ws.Range(1, 1, 1, 7).Merge();
            ws.Cell(1, 1).Value = $"WORKFORCE REPORT {report.From:yyyy-MM-dd} -> {report.To:yyyy-MM-dd}";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var summary = new List<(string, int)> { ("TOTAL", report.Total), ("ACTIVE", report.Active), ("INACTIVE", report.Inactive), ("TERMINATED", report.Terminated), ("NEW HIRES", report.NewHires), ("LEFT", report.Left) };
            for (var c = 0; c < summary.Count; c++)
            {
                var label = ws.Cell(2, c + 2);
                label.Value = summary[c].Item1;
                label.Style.Font.Bold = true;
                label.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                label.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                var value = ws.Cell(3, c + 2);
                value.Value = summary[c].Item2;
                value.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
            ws.Range(2, 1, 3, summary.Count + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(2, 1, 3, summary.Count + 1).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, 1).Value = "COUNTS";
            ws.Cell(2, 1).Style.Font.Bold = true;

            var depHeaders = new[] { "DEPARTMENT", "TOTAL", "ACTIVE", "INACTIVE", "TERMINATED", "NEW HIRES", "LEFT" };
            for (var c = 0; c < depHeaders.Length; c++)
            {
                var cell = ws.Cell(5, c + 1);
                cell.Value = depHeaders[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }
            var r = 6;
            foreach (var d in report.Departments)
            {
                ws.Cell(r, 1).Value = d.DepartmentName;
                ws.Cell(r, 2).Value = d.Total;
                ws.Cell(r, 3).Value = d.Active;
                ws.Cell(r, 4).Value = d.Inactive;
                ws.Cell(r, 5).Value = d.Terminated;
                ws.Cell(r, 6).Value = d.NewHires;
                ws.Cell(r, 7).Value = d.Left;
                ws.Range(r, 2, r, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(r, 1, r, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, 7).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }
            ws.Column(1).Width = 30;
            for (var c = 2; c <= 7; c++) ws.Column(c).Width = 12;
            ws.SheetView.FreezeRows(5);

            // sheet 2: new hires
            var wsH = wb.Worksheets.Add("New Hires");
            WriteEmployeeSheet(wsH, "NEW HIRES", report.NewHireRows, hire: true);

            // sheet 3: leavers
            var wsL = wb.Worksheets.Add("Leavers");
            WriteEmployeeSheet(wsL, "LEFT EMPLOYEES", report.LeftRows, hire: false);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"WorkforceReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        private static void WriteEmployeeSheet(IXLWorksheet ws, string title, List<WorkforceReportEmployeeDto> rows, bool hire)
        {
            const int lastCol = 6;
            ws.Range(1, 1, 1, lastCol).Merge();
            ws.Cell(1, 1).Value = title;
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(1, 1, 1, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            var headers = new List<string> { "NO.", "NAME", "DEPT", "CODE" };
            headers.Add(hire ? "HIRING DATE" : "LAST UPDATE");
            headers.Add(hire ? "CONTRACT" : "STATUS");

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

            static string Contract(int t) => t switch
            {
                0 => "Full Time",
                1 => "Remote",
                2 => "Part Time",
                _ => $"{t}"
            };
            static string EStatus(int s) => s switch
            {
                0 => "Active",
                1 => "Inactive",
                2 => "Terminated",
                _ => $"{s}"
            };

            var r = 3;
            for (var i = 0; i < rows.Count; i++)
            {
                var e = rows[i];
                ws.Cell(r, 1).Value = i + 1;
                ws.Cell(r, 2).Value = e.Name;
                ws.Cell(r, 3).Value = e.DepartmentName;
                ws.Cell(r, 4).Value = e.EmployeeCode;
                if (hire)
                {
                    ws.Cell(r, 5).Value = e.HiringDate.ToString("yyyy-MM-dd");
                    ws.Cell(r, 6).Value = Contract(e.ContractType);
                }
                else
                {
                    ws.Cell(r, 5).Value = e.LastUpdated.ToString("yyyy-MM-dd");
                    ws.Cell(r, 6).Value = EStatus(e.Status);
                }
                ws.Range(r, 1, r, lastCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(r, 1, r, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            ws.Column(1).Width = 8;
            ws.Column(2).Width = 38;
            ws.Column(3).Width = 26;
            ws.Column(4).Width = 14;
            ws.Column(5).Width = 14;
            ws.Column(6).Width = 12;
            ws.SheetView.FreezeRows(2);
        }
    }
}
