namespace BrilliantSystem.Web.Models;

public class AttendanceLogDto
{
    public int EmployeeCode { get; set; }

    public DateTime DateTime { get; set; }

    public int Type { get; set; } // 0=IN, 1=OUT
}
