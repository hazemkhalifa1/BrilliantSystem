namespace BrilliantSystem.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string TaxCardNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
        public string Address { get; set; } = null!;
        public Guid TRAccountId { get; set; }
        public Guid WIPAccountId { get; set; }
        public Guid AdvancePaymentAccountId { get; set; }
        public List<InventoryTransactions> Transactions { get; set; } = null!;
        public List<SheetOffer> SheetOffers { get; set; } = null!;
    }
}
