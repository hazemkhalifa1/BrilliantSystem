namespace BrilliantSystem.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string TaxCardDocument { get; set; } = null!;
        public string CommercialRegisterDocument { get; set; } = null!;
        public string VatCertificateDocument { get; set; } = null!;
        public string? ManufacturingCertificateDocument { get; set; }
        public Guid TRAccountId { get; set; }
        public Guid WIPAccountId { get; set; }
        public Guid AdvancePaymentAccountId { get; set; }
        public List<ContactPerson> ContactPeople { get; set; } = new List<ContactPerson>();
        public List<InventoryTransactions> Transactions { get; set; } = null!;
    }
}
