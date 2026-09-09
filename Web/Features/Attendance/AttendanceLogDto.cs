namespace BrilliantSystem.Web.Models;

public class AttendanceLogDto
{
    public string EmployeeCode { get; set; } = string.Empty;

    public DateTime DateTime { get; set; }

    public int Type { get; set; } // 0=IN, 1=OUT
}
