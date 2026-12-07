using System.ComponentModel.DataAnnotations.Schema;

namespace BrilliantSystem.Domain.Entities
{
    public class SheetOffer : BaseEntity
    {
        public string Entity { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int OfferNum { get; set; }
        public string AttentionTo { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal TotalPriceExVAT { get; set; }
        public decimal VAT14 { get; set; }
        public decimal TotalPriceIncVAT { get; set; }
        public string Warranty { get; set; } = string.Empty;
        public string Payments { get; set; } = string.Empty;
        public string InstallationDate { get; set; } = string.Empty;
        public string SupplyDate { get; set; } = string.Empty;
        public string OfferValidity { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;

        // Foreign Keys
        public Guid TechEngineerId { get; set; }
        public Guid GeneralManagerId { get; set; }
        public Guid SalesEngineerId { get; set; }
        public Guid ProjectId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(TechEngineerId))]
        public virtual Employee TechEngineer { get; set; } = null!;

        [ForeignKey(nameof(GeneralManagerId))]
        public virtual Employee GeneralManager { get; set; } = null!;

        [ForeignKey(nameof(SalesEngineerId))]
        public virtual Employee SalesEngineer { get; set; } = null!;

        [ForeignKey(nameof(ProjectId))]
        public virtual Project Project { get; set; } = null!;

        public List<SheetOfferArea> SheetOfferAreas { get; set; } = new List<SheetOfferArea>();
    }
}
