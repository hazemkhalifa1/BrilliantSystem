namespace BrilliantSystem.Application.Features.Products.Dtos
{
    /// <summary>
    /// Lightweight product lookup (GET api/Products/names).
    /// Description is used by the sheet offer to print the product text
    /// under the product name, exactly like the Excel sheet.
    /// </summary>
    public class ProductNameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
