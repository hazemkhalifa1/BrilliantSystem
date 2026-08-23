namespace BrilliantSystem.Domain.Entities
{
    public class HiringDocType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<HiringDoc> HiringDocs { get; set; } = new List<HiringDoc>();
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}