using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Warehouses.Dtos;

public class WarehouseDetailsDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public List<ProductWarehouseQueryForWarehouseDto> ProductWarehouseDtos { get; set; } = new List<ProductWarehouseQueryForWarehouseDto>();
    public string Location { get; set; } = string.Empty;

    public static Expression<Func<Warehouse, WarehouseDetailsDto>> MapToResponse =>
        w => new WarehouseDetailsDto
        {
            Id = w.Id.ToString(),
            Name = w.Name,
            Location = w.Location,
            ProductWarehouseDtos = w.ProductWarehouses.Select(pw => new ProductWarehouseQueryForWarehouseDto
            {
                ProductId = pw.ProductId,
                ProductName = pw.Product.Name,
                Stock = pw.Stock
            }).ToList()
        };
}