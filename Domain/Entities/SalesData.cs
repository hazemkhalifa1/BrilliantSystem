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
        public string Question { get; set; } = string.Empty;
        public List<ContactPerson> ContactPeople { get; set; } = new List<ContactPerson>();
        public List<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();
        public Guid? RequestId { get; set; }
        public Request? Request { get; set; }

    }
}
