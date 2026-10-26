namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class CommandSheetOfferAreas
    {
        public string AreaName { get; set; } = string.Empty;
        public List<CommandSheetOfferAreaItems> SheetOfferAreaItems { get; set; } = new List<CommandSheetOfferAreaItems>();
    }
}
