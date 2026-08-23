namespace BrilliantSystem.Domain.Entities
{
    public class Cash : BaseEntity
    {
        public decimal Balance { get; set; } = 0;
        public Guid AccountId { get; set; } = Guid.Parse("2E960FBF-C9E8-4958-BE6B-B8A1DBFD8D62");
        public Account Account { get; set; } = null!;
    }
}
