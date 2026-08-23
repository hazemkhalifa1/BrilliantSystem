using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Warehouses.Dtos;

public class WarehouseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public static Expression<Func<Warehouse, WarehouseDto>> MapToResponse =>
        w => new WarehouseDto
        {
            Id = w.Id,
            Name = w.Name,
            Location = w.Location,
        };
}
