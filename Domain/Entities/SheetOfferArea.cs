namespace BrilliantSystem.Domain.Entities
{
    public class SheetOfferArea
    {
        public string AreaName { get; set; } = string.Empty;
        public Guid SheetOfferId { get; set; }
        public SheetOffer SheetOffer { get; set; } = null!;
        public List<SheetOfferAreaItem> SheetOfferAreaItems { get; set; } = new List<SheetOfferAreaItem>();
    }
}