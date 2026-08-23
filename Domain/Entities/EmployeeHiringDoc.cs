namespace BrilliantSystem.Domain.Entities
{
    public class EmployeeHiringDoc : BaseEntity
    {
        public Guid EmployeeId { get; set; }
        public Guid HiringDocId { get; set; }
        public string FilePath { get; set; } = null!;
        public DateTime? UploadDate { get; set; }
        public Employee Employee { get; set; } = null!;
        public HiringDoc HiringDoc { get; set; } = null!;
    }
}