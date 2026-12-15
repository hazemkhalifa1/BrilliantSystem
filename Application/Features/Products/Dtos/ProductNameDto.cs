using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Products.Dtos
{
    /// <summary>
    /// Lightweight product lookup (GET api/Products/names).
    /// Description is used by the sheet offer to print the product text
    /// under the product name, exactly like the Excel sheet.
    /// SellingPrice is the default unit price used by the sheet offer.
    /// </summary>
    public class ProductNameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProductType Type { get; set; }
        public decimal SellingPrice { get; set; }
        public Guid BrandId { get; set; }
        public Guid? CategoryId { get; set; }
        public List<Guid> SectorIds { get; set; } = new();
    }
}
