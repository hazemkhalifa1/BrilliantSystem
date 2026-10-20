using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Cashs.Commands.CreateCash;
using BrilliantSystem.Application.Features.Cashs.Commands.DeleteCash;
using BrilliantSystem.Application.Features.Cashs.Commands.UpdateCash;
using BrilliantSystem.Application.Features.Cashs.Dto;
using BrilliantSystem.Application.Features.Cashs.Queries.GetAllCashs;
using BrilliantSystem.Application.Features.Cashs.Queries.GetCashById;
using BrilliantSystem.Application.Features.CashTransactions.Commands.CreateCashTransaction;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class CashController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.View)]
        [ProducesResponseType(typeof(ApiResponse<CashDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CashDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetCashByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<CashDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Cash.View)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CashDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<CashDto>>>> GetCashs(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllCashsQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<IReadOnlyList<CashDto>>.SuccessResult(result));
        }

        [HttpGet("{id:guid}/export")]
        [Authorize(Policy = Permissions.Cash.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportCash(Guid id, CancellationToken cancellationToken)
        {
            var cash = await Mediator.Send(new GetCashByIdQuery(id), cancellationToken);

            using var wb = new XLWorkbook();

            void StyleTitle(IXLWorksheet sheet, string title, int cols)
            {
                sheet.Range(1, 1, 1, cols).Merge();
                sheet.Cell(1, 1).Value = title;
                sheet.Cell(1, 1).Style.Font.Bold = true;
                sheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
                sheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                sheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Range(1, 1, 1, cols).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Range(1, 1, 1, cols).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            void StyleHeader(IXLWorksheet sheet, int row, int cols)
            {
                for (var c = 1; c <= cols; c++)
                {
                    var cell = sheet.Cell(row, c);
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }
            }

            var overview = wb.Worksheets.Add("Cash");
            StyleTitle(overview, "CASH ACCOUNT", 2);
            overview.Cell(2, 1).Value = "NAME";
            overview.Cell(2, 2).Value = "BALANCE";
            StyleHeader(overview, 2, 2);
            overview.Cell(3, 1).Value = cash.Name;
            overview.Cell(3, 2).Value = cash.Balance;
            overview.Cell(3, 2).Style.NumberFormat.Format = "#,##0.00";
            overview.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            overview.Range(3, 1, 3, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            overview.Range(3, 1, 3, 2).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            overview.Column(1).Width = 40;
            overview.Column(2).Width = 16;

            var advances = wb.Worksheets.Add("Advances");
            StyleTitle(advances, "PENDING ADVANCES", 4);
            string[] advHeaders = { "NO.", "DOC", "EMPLOYEE", "AMOUNT" };
            for (var c = 0; c < advHeaders.Length; c++) advances.Cell(2, c + 1).Value = advHeaders[c];
            StyleHeader(advances, 2, 4);
            var ar = 3;
            foreach (var (adv, idx) in cash.Advances.Select((x, i) => (x, i)))
            {
                advances.Cell(ar, 1).Value = idx + 1;
                advances.Cell(ar, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                advances.Cell(ar, 2).Value = adv.DocNum;
                advances.Cell(ar, 3).Value = adv.EmployeeName;
                advances.Cell(ar, 4).Value = adv.Amount;
                advances.Cell(ar, 4).Style.NumberFormat.Format = "#,##0.00";
                advances.Cell(ar, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                advances.Range(ar, 1, ar, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                advances.Range(ar, 1, ar, 4).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ar++;
            }
            advances.Column(1).Width = 8;
            advances.Column(2).Width = 14;
            advances.Column(3).Width = 40;
            advances.Column(4).Width = 16;

            var categories = wb.Worksheets.Add("Categories");
            StyleTitle(categories, "MONETARY CATEGORIES", 4);
            string[] catHeaders = { "NO.", "CATEGORY", "QTY", "TOTAL" };
            for (var c = 0; c < catHeaders.Length; c++) categories.Cell(2, c + 1).Value = catHeaders[c];
            StyleHeader(categories, 2, 4);
            var orderedCategories = cash.MonetaryCategories.OrderByDescending(x => x.Category).ToList();
            var cr = 3;
            foreach (var (mc, idx) in orderedCategories.Select((x, i) => (x, i)))
            {
                categories.Cell(cr, 1).Value = idx + 1;
                categories.Cell(cr, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                categories.Cell(cr, 2).Value = mc.Category;
                categories.Cell(cr, 2).Style.NumberFormat.Format = "#,##0.00";
                categories.Cell(cr, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                categories.Cell(cr, 3).Value = mc.Balance;
                categories.Cell(cr, 3).Style.NumberFormat.Format = "#,##0";
                categories.Cell(cr, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                categories.Cell(cr, 4).Value = mc.Category * mc.Balance;
                categories.Cell(cr, 4).Style.NumberFormat.Format = "#,##0.00";
                categories.Cell(cr, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                categories.Range(cr, 1, cr, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                categories.Range(cr, 1, cr, 4).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                cr++;
            }
            if (orderedCategories.Count > 0)
            {
                categories.Range(cr, 1, cr, 2).Merge();
                categories.Cell(cr, 1).Value = "TOTAL";
                categories.Cell(cr, 3).Value = orderedCategories.Sum(x => x.Balance);
                categories.Cell(cr, 4).Value = orderedCategories.Sum(x => x.Category * x.Balance);
                for (var c = 1; c <= 4; c++)
                {
                    categories.Cell(cr, c).Style.Font.Bold = true;
                    categories.Cell(cr, c).Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
                    categories.Cell(cr, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                categories.Cell(cr, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                categories.Cell(cr, 3).Style.NumberFormat.Format = "#,##0";
                categories.Cell(cr, 4).Style.NumberFormat.Format = "#,##0.00";
                categories.Range(cr, 1, cr, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                categories.Range(cr, 1, cr, 4).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }
            categories.Column(1).Width = 8;
            categories.Column(2).Width = 24;
            categories.Column(3).Width = 16;
            categories.Column(4).Width = 16;

            var transactions = wb.Worksheets.Add("Transactions");
            StyleTitle(transactions, "CASH TRANSACTIONS", 6);
            string[] txHeaders = { "DATE", "DOC", "DESCRIPTION", "ACCOUNT", "TYPE", "AMOUNT" };
            for (var c = 0; c < txHeaders.Length; c++) transactions.Cell(2, c + 1).Value = txHeaders[c];
            StyleHeader(transactions, 2, 6);
            var tr = 3;
            foreach (var ct in cash.CashTransactions)
            {
                transactions.Cell(tr, 1).Value = ct.Date.ToDateTime(TimeOnly.MinValue);
                transactions.Cell(tr, 1).Style.NumberFormat.Format = "dd/MM/yyyy";
                transactions.Cell(tr, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                transactions.Cell(tr, 2).Value = ct.DocNum;
                transactions.Cell(tr, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                transactions.Cell(tr, 3).Value = ct.Description;
                transactions.Cell(tr, 4).Value = ct.AccountName;
                transactions.Cell(tr, 5).Value = (int)ct.TransactionType == 0 ? "IN" : "OUT";
                transactions.Cell(tr, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                transactions.Cell(tr, 6).Value = ct.Amount;
                transactions.Cell(tr, 6).Style.NumberFormat.Format = "#,##0.00";
                transactions.Cell(tr, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                transactions.Range(tr, 1, tr, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                transactions.Range(tr, 1, tr, 6).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                tr++;
            }
            transactions.Column(1).Width = 14;
            transactions.Column(2).Width = 10;
            transactions.Column(3).Width = 45;
            transactions.Column(4).Width = 30;
            transactions.Column(5).Width = 10;
            transactions.Column(6).Width = 16;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CashDetails_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Cash.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Create(
            [FromBody] CreateCashCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<bool>>> Update(
            Guid id,
            [FromBody] UpdateCashCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash updated."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Cash.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteCashCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Cash deleted."));
        }

        [HttpPost("{id:guid}/transactions")]
        [Authorize(Policy = Permissions.Cash.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> CreateTransaction(
            Guid id,
            [FromBody] CreateCashTransactionCommand command,
            CancellationToken cancellationToken)
        {
            command.CashId = id;
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Cash transaction created."));
        }
    }
}
