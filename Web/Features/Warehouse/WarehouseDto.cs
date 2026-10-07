namespace BrilliantSystem.Web.Models;

public class WarehouseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Mirrors Application.Features.Common.Dtos.ItemNameDto (GET api/Warehouses/names).
/// </summary>
public class WarehouseNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
