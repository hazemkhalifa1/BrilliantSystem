namespace BrilliantSystem.Web.Models;

public class ProductCategorySectorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProductCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public List<ProductCategorySectorDto> Sectors { get; set; } = new();
    public Guid? ParentCategoryId { get; set; }
}

public class ProductCategoryName
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
}
