namespace BrilliantSystem.Domain.Entities
{
    public class Project : BaseEntity
    {
        public int ProjectNum { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();
        public string Description { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}
