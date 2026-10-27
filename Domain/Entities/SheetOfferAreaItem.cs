namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferAreaItem
    {
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }

        /// <summary>Print this item on a new page (manual page break, like Excel).</summary>
        public bool PageBreakBefore { get; set; }
        public string Units { get; set; } = string.Empty;
        public decimal TotalPrice { get => Price * Quantity; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public SheetOfferArea SheetOfferArea { get; set; } = null!;
    }
}