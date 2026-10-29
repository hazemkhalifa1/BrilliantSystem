namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class CommandSheetOfferAreaItems
    {
        /// <summary>"1", "1.1", "1.2", "2" ...</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Free-text description for sub items (no product).</summary>
        public string Description { get; set; } = string.Empty;
        public Guid? ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }

        /// <summary>Manual page break before this item (like Excel row breaks).</summary>
        public bool PageBreakBefore { get; set; }
        public string Units { get; set; } = string.Empty;
    }
}
