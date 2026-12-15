namespace BrilliantSystem.Web.Models;

public class ProductListItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExternalCode { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public Guid BrandId { get; set; }
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public List<ProductAdditionalItem>? AdditionalItems { get; set; }
}

public class ProductAdditionalItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InternalCode { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }
}

public class ProductNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Type { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid BrandId { get; set; }
    public Guid? CategoryId { get; set; }
    public List<Guid> SectorIds { get; set; } = new();
}
