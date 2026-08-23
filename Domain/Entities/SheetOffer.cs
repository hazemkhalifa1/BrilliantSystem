using System.ComponentModel.DataAnnotations.Schema;

namespace BrilliantSystem.Domain.Entities
{
    public class SheetOffer : BaseEntity
    {
        public string Entity { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string AttentionTo { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal TotalPriceExVAT { get; set; }
        public decimal VAT14 { get; set; }
        public decimal TotalPriceIncVAT { get; set; }
        public string Warranty { get; set; } = string.Empty;
        public string Payments { get; set; } = string.Empty;
        public DateTime InstallationDate { get; set; }
        public DateTime SupplyDate { get; set; }
        public DateTime OfferValidity { get; set; }
        public string Note { get; set; } = string.Empty;
        // Foreign Keys
        public Guid TechEngineerId { get; set; }
        public Guid GeneralManagerId { get; set; }
        public Guid CustomerId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(TechEngineerId))]
        public virtual Employee TechEngineer { get; set; } = new Employee();

        [ForeignKey(nameof(GeneralManagerId))]
        public virtual Employee GeneralManager { get; set; } = new Employee();

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = new Customer();

        public List<SheetOfferArea> SheetOfferAreas { get; set; } = new List<SheetOfferArea>();
    }
}
