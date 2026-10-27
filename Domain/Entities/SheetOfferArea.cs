namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferArea
    {
        public string AreaName { get; set; } = string.Empty;

        /// <summary>Print this area on a new page (manual page break, like Excel).</summary>
        public bool PageBreakBefore { get; set; }
        public Guid SheetOfferId { get; set; }
        public SheetOffer SheetOffer { get; set; } = null!;
        public List<SheetOfferAreaItem> SheetOfferAreaItems { get; set; } = new List<SheetOfferAreaItem>();
    }
}