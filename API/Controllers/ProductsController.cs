using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Products.Commands;
using BrilliantSystem.Application.Features.Products.Dtos;
using BrilliantSystem.Application.Features.Products.Queries;
using BrilliantSystem.Application.Features.Products.Queries.ExportProducts;
using BrilliantSystem.Application.Features.Products.Queries.GetProductById;
using BrilliantSystem.Application.Features.Products.Queries.GetProductCardById;
using BrilliantSystem.Application.Features.Products.Queries.GetProductNames;
using BrilliantSystem.Application.Features.Products.Queries.GetProductsCount;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Enums;
using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers;

public class ProductsController : BaseAPIController
{
    private bool CanViewPrice => User.HasClaim(Permissions.ClaimType, Permissions.Products.ViewPrice);

    /// <summary>
    /// Lightweight Id/Name lookup for dropdowns. Pass <paramref name="productType"/>
    /// (0 = FinalProduct, 1 = SparePart) to narrow the list; omit it for all products.
    /// </summary>
    [HttpGet("names")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<ProductNameDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<List<ProductNameDto>>>> GetNames(
        [FromQuery] ProductType? productType = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] Guid? sectorId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetProductNamesQuery(productType, categoryId, sectorId), cancellationToken);
        return Ok(ApiResponse<List<ProductNameDto>>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProductByIdQuery(id, CanViewPrice), cancellationToken);
        return Ok(ApiResponse<ProductDto>.SuccessResult(result));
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
            ws1.Cell("A8").Value = "Unit Purchase Price";
            ws1.Cell("B8").Value = result.PurchasePrice;
            ws1.Cell("B8").Style.NumberFormat.Format = "#,##0.00";
            ws1.Cell("A9").Value = "Unit Selling Price";
            ws1.Cell("B9").Value = result.SellingPrice;
            ws1.Cell("B9").Style.NumberFormat.Format = "#,##0.00";
            ws1.Cell("A10").Value = "Total Stock";
            ws1.Cell("B10").Value = result.Stock;
            ws1.Cell("B10").Style.NumberFormat.Format = "#,##0";
        }
        else
        {
            ws1.Cell("A8").Value = "Total Stock";
            ws1.Cell("B8").Value = result.Stock;
            ws1.Cell("B8").Style.NumberFormat.Format = "#,##0";
        }

        for (int i = 3; i <= (CanViewPrice ? 10 : 8); i++)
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
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ProductIndexDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductIndexDto>>>> GetProducts(
        [FromQuery] string? search = null,
        [FromQuery] Guid? brandId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] Guid? sectorId = null,
        [FromQuery] bool includeSubCategories = false,
        [FromQuery] string? type = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDesc = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetProductsQuery
            {
                Search = search,
                BrandId = brandId,
                CategoryId = categoryId,
                SectorId = sectorId,
                IncludeSubCategories = includeSubCategories,
                ProductType = type,
                SortBy = sortBy,
                SortDescending = sortDesc,
                Page = page,
                PageSize = pageSize,
                CanViewPrice = CanViewPrice
            },
            cancellationToken);

        return Ok(ApiResponse<PagedResult<ProductIndexDto>>.SuccessResult(result));
    }

    [HttpGet("export")]
    [Authorize(Policy = Permissions.Products.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportAll(
        [FromQuery] string? search,
        [FromQuery] Guid? brandId,
        [FromQuery] Guid? sectorId,
        [FromQuery] string? type,
        [FromQuery] string? sortBy,
        [FromQuery] bool sortDesc,
        CancellationToken cancellationToken)
    {
        var products = await Mediator.Send(
            new ExportProductsQuery
            {
                Search = search,
                BrandId = brandId,
                SectorId = sectorId,
                ProductType = type,
                SortBy = sortBy,
                SortDescending = sortDesc,
                CanViewPrice = CanViewPrice
            },
            cancellationToken);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Products");

        var headers = new List<string> { "NO.", "NAME", "INTERNAL CODE", "EXTERNAL CODE", "BRAND", "TYPE" };
        if (CanViewPrice)
        {
            headers.Add("PURCHASE PRICE");
            headers.Add("SELLING PRICE");
        }
        headers.Add("STOCK");

        ws.Range(1, 1, 1, headers.Count).Merge();
        ws.Cell(1, 1).Value = "PRODUCTS";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(45, 45, 45);
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Range(1, 1, 1, headers.Count).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(1, 1, 1, headers.Count).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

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

        var purchaseCol = CanViewPrice ? headers.Count - 2 : 0;
        var sellingCol = CanViewPrice ? headers.Count - 1 : 0;
        var stockCol = headers.Count;
        var r = 3;
        foreach (var p in products)
        {
            ws.Cell(r, 1).Value = r - 2;
            ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(r, 2).Value = p.Name;
            ws.Cell(r, 3).Value = p.InternalCode;
            ws.Cell(r, 4).Value = p.ExternalCode;
            ws.Cell(r, 5).Value = p.BrandName;
            ws.Cell(r, 6).Value = p.ProductType.ToUpperInvariant();
            ws.Cell(r, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            if (CanViewPrice)
            {
                ws.Cell(r, purchaseCol).Value = p.PurchasePrice;
                ws.Cell(r, purchaseCol).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, purchaseCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(r, sellingCol).Value = p.SellingPrice;
                ws.Cell(r, sellingCol).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(r, sellingCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            ws.Cell(r, stockCol).Value = p.Stock;
            ws.Cell(r, stockCol).Style.NumberFormat.Format = "#,##0";
            ws.Cell(r, stockCol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Range(r, 1, r, headers.Count).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(r, 1, r, headers.Count).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            r++;
        }

        ws.Column(1).Width = 7;
        ws.Column(2).Width = 50;
        ws.Column(3).Width = 20;
        ws.Column(4).Width = 30;
        ws.Column(5).Width = 20;
        ws.Column(6).Width = 14;
        ws.Column(7).Width = CanViewPrice ? 16 : 12;
        if (CanViewPrice)
        {
            ws.Column(8).Width = 16;
            ws.Column(9).Width = 12;
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Products_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "Product created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.Products.Update)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        command.PreservePrice = !CanViewPrice;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(ApiResponse<bool>.SuccessResult(result, "Product updated."));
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
