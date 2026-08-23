namespace BrilliantSystem.Domain.Entities
{
    public class HiringDoc : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid HiringDocTypeId { get; set; }

        public List<EmployeeHiringDoc> EmployeeHiringDoc { get; set; } = new List<EmployeeHiringDoc>();
        public HiringDocType HiringDocType { get; set; } = new HiringDocType();
    }
}