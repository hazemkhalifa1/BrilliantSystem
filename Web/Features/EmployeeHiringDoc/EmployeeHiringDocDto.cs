namespace BrilliantSystem.Web.Models;

public class EmployeeHiringDocDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid HiringDocId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string HiringDocName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime? UploadDate { get; set; }
    public bool NoNeed { get; set; }
    public string Notes { get; set; } = string.Empty;
}
