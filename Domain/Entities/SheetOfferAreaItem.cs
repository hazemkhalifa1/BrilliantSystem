namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferAreaItem
    {
        /// <summary>Position of the row inside the area: "1", "1.1", "1.2", "2" ...</summary>
        public string Code { get; set; } = "1";
        public decimal Quantity { get; set; }

        /// <summary>Free-text description. Used by sub items, which have no product.</summary>
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }

        /// <summary>Print this item on a new page (manual page break, like Excel).</summary>
        public bool PageBreakBefore { get; set; }
        public string Units { get; set; } = string.Empty;
        public decimal TotalPrice { get => Price * Quantity; }

        /// <summary>Empty for sub items: they are described by <see cref="Description"/>.</summary>
        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }
        public SheetOfferArea SheetOfferArea { get; set; } = null!;
    }
}
