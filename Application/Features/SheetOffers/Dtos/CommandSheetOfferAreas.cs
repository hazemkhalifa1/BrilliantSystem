namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    public class CommandSheetOfferAreas
    {
        public string AreaName { get; set; } = string.Empty;

        /// <summary>Manual page break before this area (like Excel row breaks).</summary>
        public bool PageBreakBefore { get; set; }
        public List<CommandSheetOfferAreaItems> SheetOfferAreaItems { get; set; } = new List<CommandSheetOfferAreaItems>();
    }
}
