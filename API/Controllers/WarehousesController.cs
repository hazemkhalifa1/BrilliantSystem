using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Warehouses.Commands;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Application.Features.Warehouses.Queries;
using BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehouseNames;
using BrilliantSystem.Application.Features.Warehouses.Queries.GetWarehousesCount;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class WarehousesController : BaseAPIController
{

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetWarehouseNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetWarehouseByIdQuery { Id = id };
        var result = await Mediator.Send(request, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result));
    }

    [HttpGet("count")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetWarehousesCountQuery(), cancellationToken);
        return Ok(ApiResponse<int>.SuccessResult(result));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<WarehouseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseDto>>>> GetWarehouses(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetWarehousesQuery { Search = search, Page = page, PageSize = pageSize },
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<WarehouseDto>>.SuccessResult(result));
    }

    [HttpGet("export")]
    [Authorize(Policy = Permissions.Warehouses.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportWarehouses(
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var warehouses = new List<WarehouseDto>();
        var page = 1;
        while (page <= 200)
        {
            var batch = await Mediator.Send(
                new GetWarehousesQuery { Search = search, Page = page, PageSize = 500 },
                cancellationToken);
            warehouses.AddRange(batch);
            if (batch.Count < 500) break;
            page++;
        }

        using var wb = new XLWorkbook();

        var ws = wb.Worksheets.Add("Warehouses");
        ws.Range("A1:C1").Merge();
        ws.Cell("A1").Value = "WAREHOUSES";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        ws.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Range("A1:C1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range("A1:C1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        string[] headers = { "NO.", "NAME", "LOCATION" };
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
        for (var i = 0; i < warehouses.Count; i++)
        {
            ws.Cell(r, 1).Value = i + 1;
            ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(r, 2).Value = warehouses[i].Name;
            ws.Cell(r, 3).Value = warehouses[i].Location;
            ws.Range(r, 1, r, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(r, 1, r, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            r++;
        }
        ws.Column(1).Width = 8;
        ws.Column(2).Width = 40;
        ws.Column(3).Width = 40;

        var stock = wb.Worksheets.Add("Stock");
        stock.Range("A1:C1").Merge();
        stock.Cell("A1").Value = "WAREHOUSE STOCK";
        stock.Cell("A1").Style.Font.Bold = true;
        stock.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        stock.Cell("A1").Style.Font.FontColor = XLColor.White;
        stock.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        stock.Range("A1:C1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        stock.Range("A1:C1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        string[] stockHeaders = { "WAREHOUSE", "PRODUCT", "STOCK" };
        for (var c = 0; c < stockHeaders.Length; c++)
        {
            var cell = stock.Cell(2, c + 1);
            cell.Value = stockHeaders[c];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        var sr = 3;
        foreach (var w in warehouses)
        {
            var det = await Mediator.Send(new GetWarehouseByIdQuery { Id = w.Id }, cancellationToken);
            if (det?.ProductWarehouseDtos is null || det.ProductWarehouseDtos.Count == 0) continue;
            foreach (var pw in det.ProductWarehouseDtos)
            {
                stock.Cell(sr, 1).Value = det.Name;
                stock.Cell(sr, 2).Value = pw.ProductName;
                stock.Cell(sr, 3).Value = pw.Stock;
                stock.Cell(sr, 3).Style.NumberFormat.Format = "#,##0.00";
                stock.Cell(sr, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                stock.Range(sr, 1, sr, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                stock.Range(sr, 1, sr, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                sr++;
            }
        }
        stock.Column(1).Width = 40;
        stock.Column(2).Width = 60;
        stock.Column(3).Width = 16;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Warehouses_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Warehouses.Create)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Create(
        [FromBody] CreateWarehouseCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result, "Warehouse created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.Update)]
    [ProducesResponseType(typeof(ApiResponse<WarehouseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WarehouseDetailsDto>>> Update(
        Guid id,
        [FromBody] UpdateWarehouseCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<WarehouseDetailsDto>.SuccessResult(result, "Warehouse updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Warehouses.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteWarehouseCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Warehouse deleted."));
    }
}
