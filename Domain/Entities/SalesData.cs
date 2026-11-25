namespace BrilliantSystem.Domain.Entities
{
    public class SalesData : BaseEntity
    {
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; } = null!;

        public string Location { get; set; } = string.Empty;
        public string FactoryType { get; set; } = string.Empty;
        public string FactoryName { get; set; } = string.Empty;
        public string FactoryStatus { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
        public string AdminPhoneNum { get; set; } = string.Empty;
        public string AdminJob { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public Guid? RequestId { get; set; }
        public Request? Request { get; set; }

    }
}
