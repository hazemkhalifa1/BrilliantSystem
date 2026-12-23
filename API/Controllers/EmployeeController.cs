using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.DeleteEmployeeFile;
using BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee;
using BrilliantSystem.Application.Features.Employees.Commands.UploadEmployeeFile;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails;
using BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeFile;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeNamesByDepartmentName;
using BrilliantSystem.Application.Features.Employees.Queries.GetEmployeesCount;
using BrilliantSystem.Application.Features.Employees.Queries.GetMissingDocForAllEmployees;
using BrilliantSystem.Application.Features.Employees.Queries.GetWorkforceReport;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class EmployeeController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(Guid id, [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetEmployeeByIdQuery(id, from ?? DateOnly.MinValue, to), cancellationToken);
            return Ok(ApiResponse<EmployeeProfileDto>.SuccessResult(result));
        }

        [HttpPost("{id:guid}/files")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> UploadFile(
            Guid id,
            IFormFile file,
            [FromForm] string field,
            CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.Update)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.Update);
            if (!canView) return Unauthorized();
            if (file is null || file.Length == 0)
                return BadRequest(ApiResponse<object>.FailureResult("No file provided."));

            var command = new UploadEmployeeFileCommand
            {
                EmployeeId = id,
                Field = ParseFileField(field),
                File = file
            };
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "File uploaded."));
        }

        [HttpDelete("{id:guid}/files/{index:int}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> DeleteFile(
            Guid id,
            int index,
            [FromQuery] string field,
            CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.Update)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.Update);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new DeleteEmployeeFileCommand
            {
                EmployeeId = id,
                Field = ParseFileField(field),
                Index = index
            }, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "File removed."));
        }

        [HttpGet("{id:guid}/files/{index:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFile(
            Guid id,
            int index,
            [FromQuery] string field,
            CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var filePath = await Mediator.Send(new GetEmployeeFileQuery
            {
                EmployeeId = id,
                Field = ParseFileField(field),
                Index = index
            }, cancellationToken);

            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
                return NotFound(ApiResponse<object>.FailureResult("File not found on server."));

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var contentType = Path.GetExtension(filePath).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
            return File(stream, contentType);
        }

        private static EmployeeFileField ParseFileField(string? field) => field?.Trim().ToLowerInvariant() switch
        {
            "custodies" or "custody" => EmployeeFileField.Custodies,
            "permissions" or "permission" => EmployeeFileField.Permissions,
            "warning" => EmployeeFileField.Warning,
            _ => throw new ArgumentException("field must be custodies, permissions or warning.")
        };

        [HttpGet("count")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<int>>> GetCount(EmployeeType? type = null)
        {
            var canView = User.IsInRole(Roles.Admin)
                || User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
                || User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetEmployeesCountQuery(type));
            return Ok(ApiResponse<int>.SuccessResult(result));
        }

        [HttpGet("names")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<EmployeeNameDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<EmployeeNameDto>>>> GetNames(
            [FromQuery] string? departmentName = null,
            [FromQuery] EmployeeType? type = null,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(new GetEmployeeNamesByDepartmentNameQuery(departmentName, type), cancellationToken);
            return Ok(ApiResponse<List<EmployeeNameDto>>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<EmployeeDto>>>> GetEmployees(
            [FromQuery] EmployeeType type,
            [FromQuery] string? search = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] EmployeeStatus? status = null,
            [FromQuery] bool? documentStatus = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
                || User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
                || (type == EmployeeType.Projects && User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View));
            if (!canView) return Unauthorized();

            var result = await Mediator.Send(
                new GetAllEmployeesQuery
                {
                    EmployeeType = type,
                    Search = search,
                    DepartmentId = departmentId,
                    Status = status,
                    DocumentStatus = documentStatus,
                    from = from ?? DateOnly.MinValue,
                    to = to,
                    Page = page,
                    PageSize = pageSize,
                    SortBy = sortBy,
                    SortDescending = sortDescending
                },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<EmployeeDto>>.SuccessResult(result));
        }

        [HttpGet("info/export")]
        [Authorize]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportInfo(
            [FromQuery] string? search = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] EmployeeStatus? status = null,
            [FromQuery] bool? documentStatus = null,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var employees = new List<EmployeeDto>();
            var page = 1;
            while (page <= 200)
            {
                var batch = await Mediator.Send(
                    new GetAllEmployeesQuery { Search = search, DepartmentId = departmentId, Status = status, DocumentStatus = documentStatus, Page = page, PageSize = 500 },
                    cancellationToken);
                employees.AddRange(batch.Items);
                if (batch.Items.Count < 500) break;
                page++;
            }
            employees = employees.OrderBy(e => e.Name).ToList();
            var canViewSalary = User.IsInRole("Admin") || User.HasClaim("permission", Permissions.Salaries.View);
            var lastCol = canViewSalary ? 14 : 13;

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

            var headers = new List<string> { "NO.", "NAME", "TITLE", "DEPARTMENT", "CODE", "EMAIL", "PERSONAL PHONE", "COMPANY PHONE", "LEVEL", "ATTENDANCE", "LATE", "STATUS", "RENEW CONTRACT DATE" };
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
                ws.Cell(r, 10).Value = e.HiringDate;
                ws.Cell(r, 11).Value = e.DocumentStatus ? "Completed" : "InComplete";
                ws.Cell(r, 12).Value = e.Status;
                ws.Cell(r, 13).Value = e.RenewContractDate?.ToString("yyyy-MM-dd") ?? "-";


                ws.Range(r, 1, r, lastCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                if (canViewSalary)
                {
                    ws.Cell(r, 14).Value = e.Salary;
                    ws.Cell(r, 14).Style.NumberFormat.Format = "#,##0.00";
                    ws.Cell(r, 14).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                ws.Range(r, 1, r, lastCol).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, lastCol).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }
            ws.Column(1).Width = 8;
            ws.Column(2).Width = 35;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 30;
            ws.Column(5).Width = 15;
            ws.Column(6).Width = 30;
            ws.Column(7).Width = 18;
            ws.Column(8).Width = 18;
            ws.Column(9).Width = 14;
            ws.Column(10).Width = 12;
            ws.Column(11).Width = 12;
            ws.Column(12).Width = 14;
            ws.Column(13).Width = 22;
            if (canViewSalary) ws.Column(14).Width = 15;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Employees_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpGet("attendance/export")]
        [Authorize]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportAttendance(
            [FromQuery] string? search = null,
            [FromQuery] EmployeeType? employeeType = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] EmployeeStatus? status = null,
            [FromQuery] bool? documentStatus = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var employees = new List<EmployeeDto>();
            var page = 1;
            while (page <= 200)
            {
                var batch = await Mediator.Send(
                    new GetAllEmployeesQuery { EmployeeType = employeeType, Search = search, DepartmentId = departmentId, Status = status, DocumentStatus = documentStatus, from = from ?? DateOnly.MinValue, to = to, Page = page, PageSize = 500 },
                    cancellationToken);
                employees.AddRange(batch.Items);
                if (batch.Items.Count < 500) break;
                page++;
            }
            employees = employees.OrderBy(e => e.Name).ToList();
            var canViewSalary = User.IsInRole("Admin") || User.HasClaim("permission", Permissions.Salaries.View);

            using var wb = new XLWorkbook();
            if (employees.Count == 0)
            {
                var empty = wb.Worksheets.Add("Employees");
                empty.Cell(1, 1).Value = "No employees.";
            }

            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < employees.Count; i++)
            {
                var data = await Mediator.Send(new ExportEmployeeDetailsQuery(employees[i].Id, from, to), cancellationToken);
                var sheetName = MakeSheetName(data.Name, data.EmployeeCode.ToString(), i + 1, usedNames);
                FillEmployeeDetailsSheet(wb, data, canViewSalary, sheetName);
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Employees_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        private static string MakeSheetName(string name, string code, int index, HashSet<string> used)
        {
            static string Clean(string value)
            {
                var invalid = new[] { ':', '\\', '/', '?', '*', '[', ']' };
                var chars = (value ?? string.Empty).Select(ch => invalid.Contains(ch) ? ' ' : ch).ToArray();
                return new string(chars).Trim();
            }

            var baseName = Clean(name);
            if (string.IsNullOrWhiteSpace(baseName)) baseName = Clean(code);
            if (string.IsNullOrWhiteSpace(baseName)) baseName = $"Employee {index}";
            if (baseName.Length > 31) baseName = baseName[..31].Trim();

            var candidate = baseName;
            var suffix = 2;
            while (!used.Add(candidate))
            {
                var tail = $" {suffix++}";
                var cut = Math.Max(1, 31 - tail.Length);
                candidate = baseName.Length > cut ? baseName[..cut].TrimEnd() + tail : baseName + tail;
            }
            return candidate;
        }

        [HttpGet("{id:guid}/export")]
        [Authorize]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportDetails(
            Guid id,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var data = await Mediator.Send(new ExportEmployeeDetailsQuery(id, from, to), cancellationToken);
            var canViewSalary = User.IsInRole("Admin") || User.HasClaim("permission", Permissions.Salaries.View);

            using var wb = new XLWorkbook();
            FillEmployeeDetailsSheet(wb, data, canViewSalary, "Employee Details");

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{data.Name}_Details_{data.EmployeeCode}_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        private static void FillEmployeeDetailsSheet(XLWorkbook wb, EmployeeDetailsExportDto data, bool canViewSalary, string sheetName)
        {
            var ws = wb.Worksheets.Add(sheetName);
            // Layout: left = employee info (A:B), gap (C), right = tables (D:I) => 9 cols total
            const int lastCol = 11;
            const int rightStart = 4; // column D
            const int rightCols = 8;  // D..I

            static void StyleBox(IXLRange range, XLColor? fill = null, bool bold = false, XLColor? font = null, XLAlignmentHorizontalValues h = XLAlignmentHorizontalValues.Left)
            {
                range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                range.Style.Alignment.Horizontal = h;
                range.Style.Alignment.WrapText = true;
                if (fill is not null) range.Style.Fill.BackgroundColor = fill;
                range.Style.Font.Bold = bold;
                if (font is not null) range.Style.Font.FontColor = font;
            }

            int Banner(int row, int col, int colSpan, string title, XLColor? fill = null)
            {
                var range = ws.Range(row, col, row, col + colSpan - 1);
                range.Merge();
                ws.Cell(row, col).Value = title;
                StyleBox(range, fill ?? XLColor.FromArgb(45, 45, 45), bold: true, font: XLColor.White, h: XLAlignmentHorizontalValues.Center);
                ws.Row(row).Height = 25;
                return row + 1;
            }

            int Section(int row, int col, int colSpan, string title) => Banner(row, col, colSpan, title, XLColor.FromArgb(0, 70, 127));

            int WriteInfo(int row, List<(string Key, object Value)> items)
            {
                foreach (var item in items)
                {
                    ws.Cell(row, 1).Value = item.Key;
                    ws.Cell(row, 2).Value = XLCellValue.FromObject(item.Value);
                    StyleBox(ws.Range(row, 1, row, 1), XLColor.FromArgb(220, 220, 220), bold: true, h: XLAlignmentHorizontalValues.Left);
                    StyleBox(ws.Range(row, 2, row, 2), h: XLAlignmentHorizontalValues.Left);
                    row++;
                }
                return row;
            }

            int WriteTable(int row, int col, int colSpan, string[] headers, IEnumerable<object[]> dataRows, int[]? sumColumns = null, int[]? durationColumns = null)
            {
                var last = col + colSpan - 1;
                var durationSet = durationColumns is null ? null : new HashSet<int>(durationColumns);
                for (var c = 0; c < colSpan; c++)
                {
                    ws.Cell(row, col + c).Value = c < headers.Length ? headers[c] : string.Empty;
                    StyleBox(ws.Range(row, col + c, row, col + c), XLColor.FromArgb(220, 220, 220), bold: true, h: XLAlignmentHorizontalValues.Center);
                }
                row++;

                var dataStartRow = row;
                var any = false;
                foreach (var dataRow in dataRows)
                {
                    any = true;
                    for (var c = 0; c < colSpan; c++)
                    {
                        var cell = ws.Cell(row, col + c);
                        var val = c < dataRow.Length ? dataRow[c] : string.Empty;
                        cell.Value = XLCellValue.FromObject(val);
                        if (val is TimeSpan)
                            cell.Style.NumberFormat.Format = "[h]:mm:ss";
                        StyleBox(ws.Range(row, col + c, row, col + c), h: XLAlignmentHorizontalValues.Center);
                    }
                    row++;
                }

                if (!any)
                {
                    var range = ws.Range(row, col, row, last);
                    range.Merge();
                    ws.Cell(row, col).Value = "No records.";
                    StyleBox(range, h: XLAlignmentHorizontalValues.Center);
                    row++;
                }
                else if (sumColumns is { Length: > 0 })
                {
                    var dataEndRow = row - 1;
                    StyleBox(ws.Range(row, col, row, last), XLColor.FromArgb(235, 235, 235), bold: true, h: XLAlignmentHorizontalValues.Center);
                    ws.Cell(row, col).Value = "TOTAL";
                    foreach (var c in sumColumns)
                    {
                        var colLetter = XLHelper.GetColumnLetterFromNumber(col + c);
                        var sumCell = ws.Cell(row, col + c);
                        sumCell.FormulaA1 = $"=SUM({colLetter}{dataStartRow}:{colLetter}{dataEndRow})";
                        if (durationSet is not null && durationSet.Contains(c))
                            sumCell.Style.NumberFormat.Format = "[h]:mm:ss";
                    }
                    row++;
                }

                return row;
            }

            var info = new List<(string Key, object Value)>
            {
                ("NAME", data.Name),
                ("ANNUAL BALANCE", data.AnnualBalance),
                ("REMAINING BALANCE",data.RemainingBalance),
            };

            // Top banner across full sheet
            Banner(1, 1, lastCol, $"EMPLOYEE DETAILS  -  {data.Name}  ({data.EmployeeCode})");

            // Left: employee info
            var leftRow = 2;
            leftRow = Section(leftRow, 1, 2, "EMPLOYEE INFO");
            leftRow = WriteInfo(leftRow, info);

            // Right: attendance / leaves / permits
            var rightRow = 2;
            rightRow = Section(rightRow, rightStart, rightCols, "DAILY LOGS (ATTENDANCE)");
            rightRow = WriteTable(rightRow, rightStart, rightCols,
                new[] { "NO.", "DATE", "TIME IN", "TIME OUT", "STATUS", "LATE", "OVERTIME", "NOTES" },
                data.Logs.OrderBy(l => l.Date).Select((d, i) => new object[]
                {
                    i + 1,
                    d.Date.ToString("yyyy-MM-dd"),
                    d.TimeIn?.ToString("hh:mm:ss tt") ?? "--",
                    d.TimeOut?.ToString("hh:mm:ss tt") ?? "--",
                    d.Status,
                    d.Late == TimeSpan.Zero ? "-" : d.Late,
                    d.Overtime == TimeSpan.Zero ? "-" : d.Overtime,
                    d.Notes
                }),
                sumColumns: new[] { 5, 6 },
                durationColumns: new[] { 5, 6 });
            rightRow++;

            rightRow = Section(rightRow, rightStart, rightCols, "LEAVES");
            rightRow = WriteTable(rightRow, rightStart, rightCols,
                new[] { "NO.", "FROM", "TO", "REASON", "DAYS", "STATUS", "", "NOTES" },
                data.Leaves.Select((l, i) => new object[]
                {
                    i + 1, l.LeaveDate.ToString("yyyy-MM-dd"), l.ToDate.ToString("yyyy-MM-dd"),
                    l.Reason, l.Days, l.Status , l.Notes
                }),
                sumColumns: new[] { 4 });
            rightRow++;

            rightRow = Section(rightRow, rightStart, rightCols, "EXIT PERMITS");
            rightRow = WriteTable(rightRow, rightStart, rightCols,
                new[] { "NO.", "DATE", "TYPE", "HOURS", "STATUS", "", "", "NOTES" },
                data.Permits.Select((p, i) => new object[]
                {
                    i + 1, p.Date.ToString("yyyy-MM-dd"), p.Type, p.Hours, p.Status, p.Notes
                }),
                sumColumns: new[] { 3 });

            ws.Column(1).Width = 20; // labels
            ws.Column(2).Width = 20; // values
            ws.Column(3).Width = 4;  // gap
            ws.Column(4).Width = 6; //No
            ws.Column(5).Width = 14;    //Date
            ws.Column(6).Width = 14;    //Time In
            ws.Column(7).Width = 14;    //Time Out
            ws.Column(8).Width = 20;    //Status
            ws.Column(9).Width = 14;    //Late
            ws.Column(10).Width = 14;    //Overtime
            ws.Column(11).Width = 52;   //Notes
            ws.SheetView.FreezeRows(1);
            // keep the spacer column visually empty without styling the whole column (ClosedXML can explode on that)
            foreach (var row in ws.RowsUsed())
            {
                if (row.Height < 18) row.Height = 18;
                var gap = ws.Cell(row.RowNumber(), 3);
                gap.Style.Fill.BackgroundColor = XLColor.White;
                gap.Style.Border.OutsideBorder = XLBorderStyleValues.None;
                gap.Style.Border.InsideBorder = XLBorderStyleValues.None;
            }

        }

        [HttpGet("missing-docs")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<EmployeeWithMissingDocs>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<EmployeeWithMissingDocs>>>> GetMissingDocs(CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetMissingDocForAllEmployeesQuery(), cancellationToken);
            return Ok(ApiResponse<List<EmployeeWithMissingDocs>>.SuccessResult(result));
        }

        [HttpGet("missing-docs/export")]
        [Authorize]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportMissingDocs(CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetMissingDocForAllEmployeesQuery(), cancellationToken);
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

            ws.Column(1).Width = 8;
            ws.Column(2).Width = 40;
            ws.Column(3).Width = 50;
            ws.Row(1).Height = 25;
            ws.SheetView.FreezeRows(2);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MissingDocs_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create(
            [FromBody] CreateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
                || User.HasClaim(Permissions.ClaimType, Permissions.Employees.Create)
                || User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.Create);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Employee created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(
            Guid id,
            [FromBody] UpdateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.Update)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.Update);
            if (!canView) return Unauthorized();
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Employee updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.Delete)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.Delete);
            if (!canView) return Unauthorized();
            await Mediator.Send(new DeleteEmployeeCommand(id), cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Employee deleted."));
        }

        [HttpGet("workforce-report")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<WorkforceReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWorkforceReport(DateOnly? from = null, DateOnly? to = null, int? Status = null, CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var result = await Mediator.Send(new GetWorkforceReportQuery(from, to, Status), cancellationToken);
            return Ok(ApiResponse<WorkforceReportDto>.SuccessResult(result));
        }

        [HttpGet("workforce-report/export")]
        [Authorize]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportWorkforceReport(DateOnly? from = null, DateOnly? to = null, int? Status = null, CancellationToken cancellationToken = default)
        {
            var canView = User.IsInRole(Roles.Admin)
|| User.HasClaim(Permissions.ClaimType, Permissions.Employees.View)
|| User.HasClaim(Permissions.ClaimType, Permissions.ProjectEmployees.View);
            if (!canView) return Unauthorized();
            var report = await Mediator.Send(new GetWorkforceReportQuery(from, to, Status), cancellationToken);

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
