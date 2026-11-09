namespace BrilliantSystem.Application.Features.Products.Dtos
{
    /// <summary>
    /// Extra product bundled with a product (AdditionalItems self M2M).
    /// </summary>
    public class ProductAdditionalItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string InternalCode { get; set; } = string.Empty;
        public decimal SellingPrice { get; set; }
    }
}
