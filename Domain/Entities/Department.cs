namespace BrilliantSystem.Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = null!;
        public Guid? ManagerId { get; set; }
        public Employee? Manager { get; set; }

        public List<Employee> Employees { get; set; } = null!;
    }
}