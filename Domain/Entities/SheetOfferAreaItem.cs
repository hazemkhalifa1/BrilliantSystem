namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferAreaItem
    {
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Units { get; set; } = string.Empty;
        public decimal TotalPrice { get => Price * Quantity; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = new Product();
        public SheetOfferArea SheetOfferArea { get; set; } = new SheetOfferArea();
    }
}