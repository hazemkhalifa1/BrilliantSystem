using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.JournalEntries.Commands.CreateJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Commands.DeleteJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Commands.EditJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Dtos;
using BrilliantSystem.Application.Features.JournalEntries.Queries.GetAllJournalEntry;
using BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalEntryById;
using BrilliantSystem.Application.Features.JournalEntries.Queries.GetJournalLines;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class JournalEntriesController : BaseAPIController
    {
        [HttpPost]
        [Authorize(Policy = Permissions.Journal.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateJournalEntryCommand command,
            CancellationToken cancellationToken)
        {
            command.CreatedByUserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Journal entry posted."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Journal.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] EditJournalEntryCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            command.CreatedByUserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Journal entry updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Journal.Delete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteJournalEntryCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Journal entry deleted."));
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Journal.View)]
        [ProducesResponseType(typeof(ApiResponse<JournalEntryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<JournalEntryDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetJournalEntryByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<JournalEntryDto>.SuccessResult(result));
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Journal.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<JournalEntryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<JournalEntryDto>>>> GetJournalEntries(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllJournalEntryQuery { Search = search ?? "", Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<JournalEntryDto>>.SuccessResult(result));
        }

        [HttpGet("lines")]
        [Authorize(Policy = Permissions.Journal.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<JournalLineResultDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<JournalLineResultDto>>>> GetJournalLines(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetJournalLinesQuery { Search = search ?? "", Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<PagedResult<JournalLineResultDto>>.SuccessResult(result));
        }

        [HttpGet("export")]
        [Authorize(Policy = Permissions.Journal.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> Export([FromQuery] string? search, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(
                new GetAllJournalEntryQuery { Search = search ?? "", Page = 1, PageSize = int.MaxValue },
                cancellationToken);

            var entries = result.Items.OrderByDescending(e => e.EntryNumber).ToList();

            using var wb = new XLWorkbook();

            // Sheet 1: Entries
            var ws1 = wb.Worksheets.Add("Entries");
            ws1.Range("A1:H1").Merge();
            ws1.Cell("A1").Value = "JOURNAL ENTRIES";
            ws1.Cell("A1").Style.Font.Bold = true;
            ws1.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws1.Cell("A1").Style.Font.FontColor = XLColor.White;
            ws1.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws1.Range("A1:H1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws1.Range("A1:H1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            string[] headers1 = { "NO.", "DOC#", "DATE", "DESCRIPTION", "SOURCE", "POSTED BY", "LINES", "TOTAL" };
            for (var c = 0; c < headers1.Length; c++)
            {
                var cell = ws1.Cell(2, c + 1);
                cell.Value = headers1[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            var r1 = 3;
            foreach (var e in entries)
            {
                ws1.Cell(r1, 1).Value = e.EntryNumber;
                ws1.Cell(r1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws1.Cell(r1, 2).Value = e.DocNum;
                ws1.Cell(r1, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws1.Cell(r1, 3).Value = e.Date.ToString("yyyy-MM-dd");
                ws1.Cell(r1, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws1.Cell(r1, 4).Value = e.Description;
                ws1.Cell(r1, 5).Value = SourceLabel((int)e.SourceType);
                ws1.Cell(r1, 6).Value = e.PostedByUserName ?? "—";
                ws1.Cell(r1, 7).Value = e.Lines.Count;
                ws1.Cell(r1, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws1.Cell(r1, 8).Value = e.Lines.Sum(l => l.DebitAmount);
                ws1.Cell(r1, 8).Style.NumberFormat.Format = "#,##0.00";
                ws1.Cell(r1, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws1.Range($"A{r1}:H{r1}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws1.Range($"A{r1}:H{r1}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r1++;
            }
            ws1.Column(1).Width = 8;
            ws1.Column(2).Width = 8;
            ws1.Column(3).Width = 12;
            ws1.Column(4).Width = 46;
            ws1.Column(5).Width = 16;
            ws1.Column(6).Width = 18;
            ws1.Column(7).Width = 8;
            ws1.Column(8).Width = 14;

            // Sheet 2: Lines
            var ws2 = wb.Worksheets.Add("Lines");
            ws2.Range("A1:H1").Merge();
            ws2.Cell("A1").Value = "JOURNAL LINES";
            ws2.Cell("A1").Style.Font.Bold = true;
            ws2.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws2.Cell("A1").Style.Font.FontColor = XLColor.White;
            ws2.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws2.Range("A1:H1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws2.Range("A1:H1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            string[] headers2 = { "ENTRY NO.", "DOC#", "DATE", "ACCOUNT", "DR", "CR", "NOTE", "POSTED BY" };
            for (var c = 0; c < headers2.Length; c++)
            {
                var cell = ws2.Cell(2, c + 1);
                cell.Value = headers2[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            var r2 = 3;
            foreach (var e in entries)
            {
                foreach (var l in e.Lines)
                {
                    ws2.Cell(r2, 1).Value = e.EntryNumber;
                    ws2.Cell(r2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws2.Cell(r2, 2).Value = e.DocNum;
                    ws2.Cell(r2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws2.Cell(r2, 3).Value = e.Date.ToString("yyyy-MM-dd");
                    ws2.Cell(r2, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws2.Cell(r2, 4).Value = $"{l.AccountName} - {l.PartialAccountName} - {l.SubAccountName} - {l.MainAccountName}";
                    if (l.DebitAmount > 0)
                    {
                        ws2.Cell(r2, 5).Value = l.DebitAmount;
                        ws2.Cell(r2, 5).Style.NumberFormat.Format = "#,##0.00";
                        ws2.Cell(r2, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    }
                    if (l.CreditAmount > 0)
                    {
                        ws2.Cell(r2, 6).Value = l.CreditAmount;
                        ws2.Cell(r2, 6).Style.NumberFormat.Format = "#,##0.00";
                        ws2.Cell(r2, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    }
                    ws2.Cell(r2, 7).Value = l.Description;
                    ws2.Cell(r2, 8).Value = e.PostedByUserName ?? "—";
                    ws2.Range($"A{r2}:H{r2}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws2.Range($"A{r2}:H{r2}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    r2++;
                }
            }
            ws2.Column(1).Width = 11;
            ws2.Column(2).Width = 8;
            ws2.Column(3).Width = 12;
            ws2.Column(4).Width = 60;
            ws2.Column(5).Width = 14;
            ws2.Column(6).Width = 14;
            ws2.Column(7).Width = 36;
            ws2.Column(8).Width = 18;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            var fileName = $"JournalEntries_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private static string SourceLabel(int sourceType) => sourceType switch
        {
            0 => "MANUAL",
            1 => "PURCHASE ORDER",
            2 => "ADD ORDER",
            3 => "RELEASE ORDER",
            4 => "SHEET OFFER",
            5 => "MFG ORDER",
            6 => "PAYROLL",
            _ => "—"
        };
    }
}
