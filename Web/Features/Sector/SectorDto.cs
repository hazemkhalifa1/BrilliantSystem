namespace BrilliantSystem.Web.Models;

public class SectorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentSectorId { get; set; }
}

/// <summary>Lightweight sector row returned by GET api/Sectors/names.</summary>
public class SectorNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
}
