using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Features.Products.Commands;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Application.Features.Products.Queries;
using BrilliantSystem.Application.Features.Products.Queries.GetProductCardById;
using BrilliantSystem.Application.Features.Products.Queries.GetProductNames;
using BrilliantSystem.Application.Features.Products.Queries.GetProductsCount;
using BrilliantSystem.Domain.Common;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class ProductsController : BaseAPIController
{
    private bool CanViewPrice => User.HasClaim(Permissions.ClaimType, Permissions.Products.ViewPrice);

    [HttpGet("names")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<List<ItemNameDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ItemNameDto>>>> GetNames(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductNamesQuery(), cancellationToken);
        return Ok(ApiResponse<List<ItemNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<ProductCardDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductCardDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductCardByIdQuery { Id = id, CanViewPrice = CanViewPrice }, cancellationToken);
        return Ok(ApiResponse<ProductCardDto>.SuccessResult(result));
    }

    [HttpGet("{id:guid}/export")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductCardByIdQuery { Id = id, CanViewPrice = CanViewPrice }, cancellationToken);

        using var wb = new XLWorkbook();

        // Sheet 1: Product Info
        var ws1 = wb.Worksheets.Add("Product");
        ws1.Range("A1:B1").Merge();
        ws1.Cell("A1").Value = "PRODUCT INFO";
        ws1.Cell("A1").Style.Font.Bold = true;
        ws1.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        ws1.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws1.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws1.Range("A1:B1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws1.Range("A1:B1").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        ws1.Cell("A2").Value = "NAME";
        ws1.Cell("B2").Value = "VALUE";
        ws1.Range("A2:B2").Style.Font.Bold = true;
        ws1.Range("A2:B2").Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
        ws1.Range("A2:B2").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        ws1.Cell("A3").Value = "Name";
        ws1.Cell("B3").Value = result.Name;
        ws1.Cell("A4").Value = "Internal Code";
        ws1.Cell("B4").Value = result.InternalCode;
        ws1.Cell("A5").Value = "External Code";
        ws1.Cell("B5").Value = result.ExternalCode;
        ws1.Cell("A6").Value = "Brand";
        ws1.Cell("B6").Value = result.BrandName;
        ws1.Cell("A7").Value = "Type";
        ws1.Cell("B7").Value = result.ProductType;
        if (CanViewPrice)
        {
            ws1.Cell("A8").Value = "Unit Price";
            ws1.Cell("B8").Value = result.Price;
            ws1.Cell("B8").Style.NumberFormat.Format = "#,##0.00";
            ws1.Cell("A9").Value = "Total Stock";
            ws1.Cell("B9").Value = result.Stock;
            ws1.Cell("B9").Style.NumberFormat.Format = "#,##0";
        }
        else
        {
            ws1.Cell("A8").Value = "Total Stock";
            ws1.Cell("B8").Value = result.Stock;
            ws1.Cell("B8").Style.NumberFormat.Format = "#,##0";
        }

        for (int i = 3; i <= (CanViewPrice ? 9 : 8); i++)
        {
            ws1.Range($"A{i}:B{i}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws1.Range($"A{i}:B{i}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        ws1.Columns(1, 2).AdjustToContents();
        ws1.Column(2).Width = 40;

        // Sheet 2: Stock Distribution
        var ws2 = wb.Worksheets.Add("Stock");
        ws2.Range("A1:B1").Merge();
        ws2.Cell("A1").Value = "STOCK DISTRIBUTION";
        ws2.Cell("A1").Style.Font.Bold = true;
        ws2.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        ws2.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws2.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws2.Range("A1:B1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        ws2.Cell("A2").Value = "WAREHOUSE";
        ws2.Cell("B2").Value = "STOCK";
        ws2.Range("A2:B2").Style.Font.Bold = true;
        ws2.Range("A2:B2").Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
        ws2.Range("A2:B2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws2.Range("A2:B2").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        var r2 = 3;
        foreach (var sw in result.ProductWarehouseDtos.OrderBy(s => s.WarehouseName))
        {
            ws2.Cell($"A{r2}").Value = sw.WarehouseName;
            ws2.Cell($"B{r2}").Value = sw.Stock;
            ws2.Cell($"B{r2}").Style.NumberFormat.Format = "#,##0";
            ws2.Cell($"B{r2}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws2.Range($"A{r2}:B{r2}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            r2++;
        }
        ws2.Columns("A").AdjustToContents();
        ws2.Column("B").Width = 12;

        // Sheet 3: Transactions
        var ws3 = wb.Worksheets.Add("Transactions");
        ws3.Range("A1:E1").Merge();
        ws3.Cell("A1").Value = "TRANSACTION LOG";
        ws3.Cell("A1").Style.Font.Bold = true;
        ws3.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        ws3.Cell("A1").Style.Font.FontColor = XLColor.White;
        ws3.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws3.Range("A1:E1").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        ws3.Cell("A2").Value = "DATE";
        ws3.Cell("B2").Value = "WAREHOUSE";
        ws3.Cell("C2").Value = "TYPE";
        ws3.Cell("D2").Value = "QUANTITY";
        ws3.Cell("E2").Value = "DESCRIPTION";
        ws3.Range("A2:E2").Style.Font.Bold = true;
        ws3.Range("A2:E2").Style.Fill.BackgroundColor = XLColor.FromArgb(220, 220, 220);
        ws3.Range("A2:E2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws3.Range("A2:E2").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        var r3 = 3;
        foreach (var t in result.TransactionDtos.OrderByDescending(x => x.Date))
        {
            ws3.Cell($"A{r3}").Value = t.Date.ToString("yyyy-MM-dd");
            ws3.Cell($"A{r3}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws3.Cell($"B{r3}").Value = t.WarehouseName;
            ws3.Cell($"C{r3}").Value = t.TransactionType;
            ws3.Cell($"C{r3}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws3.Cell($"D{r3}").Value = t.Quantity;
            ws3.Cell($"D{r3}").Style.NumberFormat.Format = "#,##0.00";
            ws3.Cell($"D{r3}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws3.Cell($"E{r3}").Value = t.Description;
            ws3.Range($"A{r3}:E{r3}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            r3++;
        }
        ws3.Column("A").Width = 12;
        ws3.Columns("B").AdjustToContents();
        ws3.Column("C").Width = 10;
        ws3.Column("D").Width = 12;
        ws3.Column("E").Width = 40;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();
        var fileName = $"Product_{(string.IsNullOrWhiteSpace(result.InternalCode) ? result.Id.ToString() : result.InternalCode)}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet("card/{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProductCardById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductCardByIdQuery { Id = id, CanViewPrice = CanViewPrice }, cancellationToken);
        return Ok(ApiResponse<ProductCardDto>.SuccessResult(result));
    }

    [HttpGet("count")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<int>>> GetCount(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductsCountQuery(), cancellationToken);
        return Ok(ApiResponse<int>.SuccessResult(result));
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetProductsQuery { Search = search, Page = page, PageSize = pageSize, CanViewPrice = CanViewPrice },
            cancellationToken);

        return Ok(ApiResponse<PagedResult<ProductDto>>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        if (!CanViewPrice) result.Price = 0;
        return Ok(ApiResponse<ProductDto>.SuccessResult(result, "Product created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Update)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(
        Guid id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        command.PreservePrice = !CanViewPrice;
        var result = await Mediator.Send(command, cancellationToken);
        if (!CanViewPrice) result.Price = 0;
        return Ok(ApiResponse<ProductDto>.SuccessResult(result, "Product updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    [ProducesResponseType(typeof(ApiResponse<Unit>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<Unit>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteProductCommand { Id = id }, cancellationToken);
        return Ok(ApiResponse<Unit>.SuccessResult(Unit.Value, "Product deleted."));
    }
}
