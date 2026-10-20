using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Accounts.Commands.CreateAccount;
using BrilliantSystem.Application.Features.Accounts.Commands.RenameAccount;
using BrilliantSystem.Application.Features.Accounts.Dtos;
using BrilliantSystem.Application.Features.Accounts.Query.GetAccountBranch;
using BrilliantSystem.Application.Features.Accounts.Query.GetChart;
using BrilliantSystem.Application.Features.Accounts.Query.GetLeafAccounts;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class AccountsController : BaseAPIController
    {
        /// <summary>
        /// Returns the full chart of accounts as a tree (or a single subtree when rootId is provided).
        /// </summary>
        [HttpGet("chart")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetChart(
            [FromQuery] Guid? rootId = null,
            CancellationToken cancellationToken = default)
        {
            var chart = await Mediator.Send(new GetChartQuery { RootId = rootId }, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(chart));
        }

        [HttpGet("chart/export")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportTrialBalance(CancellationToken cancellationToken)
        {
            var chart = await Mediator.Send(new GetChartQuery { RootId = null }, cancellationToken);

            var rows = new List<(int Depth, AccountDto Node)>();
            void Walk(IEnumerable<AccountDto> nodes, int depth)
            {
                foreach (var n in nodes)
                {
                    rows.Add((depth, n));
                    Walk(n.Children, depth + 1);
                }
            }
            Walk(chart, 0);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Trial Balance");

            ws.Range("A1:F1").Merge();
            ws.Cell("A1").Value = "TRIAL BALANCE";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell("A1").Style.Font.FontColor = XLColor.White;
            ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("A1:F1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("A1:F1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            string[] headers = { "CODE", "ACCOUNT", "TYPE", "DR", "CR", "BALANCE" };
            for (var c = 0; c < headers.Length; c++)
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
            foreach (var (depth, n) in rows)
            {
                ws.Cell(r, 1).Value = n.Code;
                ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 2).Value = n.Name;
                ws.Cell(r, 2).Style.Alignment.SetIndent(depth);
                ws.Cell(r, 3).Value = n.Type.ToString().ToUpperInvariant();
                ws.Cell(r, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 4).Value = n.TotalDr;
                ws.Cell(r, 4).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(r, 5).Value = n.TotalCr;
                ws.Cell(r, 5).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(r, 6).Value = n.Balance;
                ws.Cell(r, 6).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Range(r, 1, r, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, 6).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            var totalDr = chart.Sum(x => x.TotalDr);
            var totalCr = chart.Sum(x => x.TotalCr);
            ws.Range(r, 1, r, 3).Merge();
            ws.Cell(r, 1).Value = "TOTAL";
            ws.Cell(r, 1).Style.Font.Bold = true;
            ws.Cell(r, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
            ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(r, 4).Value = totalDr;
            ws.Cell(r, 5).Value = totalCr;
            ws.Cell(r, 6).Value = totalDr - totalCr;
            for (var c = 4; c <= 6; c++)
            {
                ws.Cell(r, c).Style.Font.Bold = true;
                ws.Cell(r, c).Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                ws.Cell(r, c).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            ws.Range(r, 1, r, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(r, 1, r, 6).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            ws.Column(1).Width = 10;
            ws.Column(2).Width = 60;
            ws.Column(3).Width = 16;
            ws.Column(4).Width = 16;
            ws.Column(5).Width = 16;
            ws.Column(6).Width = 16;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TrialBalance_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpGet("chart/coa-export")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportChartOfAccounts(
            [FromQuery] string? search = null,
            [FromQuery] int type = -1,
            CancellationToken cancellationToken = default)
        {
            var chart = await Mediator.Send(new GetChartQuery { RootId = null }, cancellationToken);

            var filtering = !string.IsNullOrWhiteSpace(search) || type >= 0;
            var rows = new List<(int Depth, AccountDto Node)>();

            bool Pass(AccountDto n)
            {
                if (type >= 0 && (int)n.Type != type) return false;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var q = search.Trim();
                    return n.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || n.Code.ToString().Contains(q);
                }
                return true;
            }

            bool AnyDescendantPasses(AccountDto n)
            {
                foreach (var c in n.Children)
                    if (Pass(c) || AnyDescendantPasses(c)) return true;
                return false;
            }

            void Walk(IEnumerable<AccountDto> nodes, int depth)
            {
                foreach (var n in nodes)
                {
                    if (!filtering || Pass(n) || AnyDescendantPasses(n))
                        rows.Add((depth, n));
                    Walk(n.Children, depth + 1);
                }
            }
            Walk(chart, 0);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Chart of Accounts");

            ws.Range("A1:D1").Merge();
            ws.Cell("A1").Value = "CHART OF ACCOUNTS";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell("A1").Style.Font.FontColor = XLColor.White;
            ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("A1:D1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("A1:D1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            string[] headers = { "CODE", "ACCOUNT", "TYPE", "LEVEL" };
            for (var c = 0; c < headers.Length; c++)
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
            foreach (var (depth, n) in rows)
            {
                ws.Cell(r, 1).Value = n.Code;
                ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 2).Value = n.Name;
                ws.Cell(r, 2).Style.Alignment.SetIndent(depth);
                ws.Cell(r, 3).Value = n.Type.ToString().ToUpperInvariant();
                ws.Cell(r, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 4).Value = n.Level;
                ws.Cell(r, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(r, 1, r, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, 4).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            ws.Column(1).Width = 10;
            ws.Column(2).Width = 60;
            ws.Column(3).Width = 16;
            ws.Column(4).Width = 10;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var fileName = $"ChartOfAccounts_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// <summary>
        /// Returns the ancestry path of an account from itself up to its root.
        /// </summary>
        [HttpGet("{leafId:guid}/branch")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<AccountDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<AccountDto>>>> GetBranch(Guid leafId, CancellationToken cancellationToken)
        {
            var branch = await Mediator.Send(new GetAccountBranchQuery { LeafId = leafId }, cancellationToken);
            return Ok(ApiResponse<List<AccountDto>>.SuccessResult(branch));
        }

        [HttpGet("leafAccounts")]
        [Authorize(Policy = Permissions.ChartOfAccounts.View)]
        [ProducesResponseType(typeof(ApiResponse<List<LeafAccountsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<LeafAccountsDto>>>> GetLeafAccounts(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLeafAccountsQuery(), cancellationToken);
            return Ok(ApiResponse<List<LeafAccountsDto>>.SuccessResult(result));
        }

        /// <summary>
        /// Creates a new account under the given parent code.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = Permissions.ChartOfAccounts.Create)]
        [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<Guid>>> Create(
            [FromBody] CreateAccountRequest request,
            CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<AccountType>(request.Type, ignoreCase: true, out var type))
            {
                return BadRequest(ApiResponse<Guid>.FailureResult($"Unknown account type '{request.Type}'."));
            }

            var id = await Mediator.Send(new CreateAccountCommand
            {
                ParentCode = request.ParentCode,
                Name = request.Name,
                Level = request.Level ?? 0,
                Type = type
            }, cancellationToken);

            return Ok(ApiResponse<Guid>.SuccessResult(id, "Account created."));
        }

        /// <summary>
        /// Renames an existing account.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.ChartOfAccounts.Update)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<string>>> Rename(
            Guid id,
            [FromBody] RenameAccountRequest request,
            CancellationToken cancellationToken)
        {
            await Mediator.Send(new RenameAccountCommand { Id = id, Name = request.Name }, cancellationToken);
            return Ok(ApiResponse<string>.SuccessResult("Account renamed."));
        }
    }

    public class CreateAccountRequest
    {
        public int ParentCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? Level { get; set; }
        public string Type { get; set; } = nameof(AccountType.Assets);
    }

    public class RenameAccountRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}