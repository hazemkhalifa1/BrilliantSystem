namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class CommandSheetOfferAreaItems
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }

        /// <summary>Manual page break before this item (like Excel row breaks).</summary>
        public bool PageBreakBefore { get; set; }
        public string Units { get; set; } = string.Empty;
    }
}
