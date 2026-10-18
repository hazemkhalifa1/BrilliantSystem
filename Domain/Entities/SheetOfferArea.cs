namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferArea
    {
        public string AreaName { get; set; } = string.Empty;
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }
        public Guid SheetOfferId { get; set; }
        public SheetOffer SheetOffer { get; set; } = null!;
        public List<SheetOfferAreaItem> SheetOfferAreaItems { get; set; } = new List<SheetOfferAreaItem>();
    }
}