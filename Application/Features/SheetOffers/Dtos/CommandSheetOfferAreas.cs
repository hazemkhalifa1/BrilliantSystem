namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class CommandSheetOfferAreas
    {
        public string AreaName { get; set; } = string.Empty;
        public string Supply { get; set; } = string.Empty;
        public bool WithIsolationsAndInstallations { get; set; }
        public List<CommandSheetOfferAreaItems> SheetOfferAreaItems { get; set; } = new List<CommandSheetOfferAreaItems>();
    }
}
