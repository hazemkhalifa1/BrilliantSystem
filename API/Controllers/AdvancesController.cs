// تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
/*
using BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.CreateAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance;
using BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance;
using BrilliantSystem.Application.Features.Advances.Dtos;
using BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById;
using BrilliantSystem.Application.Features.Advances.Query.GetAllAdvancies;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{
    public class AdvancesController : BaseAPIController
    {
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.View)]
        [ProducesResponseType(typeof(ApiResponse<AdvanceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdvanceByIdQuery(id), cancellationToken);
            return Ok(ApiResponse<AdvanceDto>.SuccessResult(result));
        }


        [HttpGet]
        [Authorize(Policy = Permissions.Advances.View)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AdvanceDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<AdvanceDto>>>> GetAdvances(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetAllAdvanciesQuery { Search = search, Page = page, PageSize = pageSize },
                cancellationToken);

            return Ok(ApiResponse<IReadOnlyList<AdvanceDto>>.SuccessResult(result));
        }

        [HttpGet("export")]
        [Authorize(Policy = Permissions.Advances.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportAdvances(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var advances = new List<AdvanceDto>();
            var page = 1;
            while (page <= 200)
            {
                var batch = await Mediator.Send(
                    new GetAllAdvanciesQuery { Search = search, Page = page, PageSize = 500 },
                    cancellationToken);
                advances.AddRange(batch);
                if (batch.Count < 500) break;
                page++;
            }
            advances = advances.OrderByDescending(a => a.AdvanceNum).ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Advances");
            ws.Range("A1:G1").Merge();
            ws.Cell("A1").Value = "ADVANCES";
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
            ws.Cell("A1").Style.Font.FontColor = XLColor.White;
            ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("A1:G1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range("A1:G1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            string[] headers = { "NO.", "DOC#", "EMPLOYEE", "DATE", "AMOUNT", "CASH", "STATUS" };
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
            foreach (var a in advances)
            {
                ws.Cell(r, 1).Value = a.AdvanceNum;
                ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 2).Value = a.DocNum;
                ws.Cell(r, 3).Value = a.EmployeeName;
                ws.Cell(r, 4).Value = a.Date.ToString("dd/MM/yyyy");
                ws.Cell(r, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(r, 5).Value = a.Amount;
                ws.Cell(r, 5).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, 6).Value = a.CashName;
                ws.Cell(r, 7).Value = a.AdvanceStutas == AdvanceStutas.Completed ? "COMPLETED" : "PENDING";
                ws.Range(r, 1, r, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(r, 1, r, 7).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                r++;
            }

            ws.Column(1).Width = 8;
            ws.Column(2).Width = 10;
            ws.Column(3).Width = 36;
            ws.Column(4).Width = 14;
            ws.Column(5).Width = 16;
            ws.Column(6).Width = 24;
            ws.Column(7).Width = 14;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var fileName = $"Advances_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Advances.Create)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> Create(
            [FromBody] CreateAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance created."));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<AdvanceDto>>> Update(
            Guid id,
            [FromBody] UpdateAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance updated."));
        }

        [HttpPost("{id:guid}/complete")]
        [Authorize(Policy = Permissions.Advances.Update)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> Complete(
            Guid id,
            [FromBody] CompleteAdvanceCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            command.UserId = CurrentUserId;
            var result = await Mediator.Send(command, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResult(result, "Advance completed."));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Advances.Delete)]
        [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await Mediator.Send(new DeleteAdvanceCommand { Id = id }, cancellationToken);
            return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Advance deleted."));
        }
    }
}
// */
