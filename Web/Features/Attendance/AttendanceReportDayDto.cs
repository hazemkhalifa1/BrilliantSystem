namespace BrilliantSystem.Web.Models;

/// <summary>Per-day people counts used by the daily chart.</summary>
public class AttendanceReportDayDto
{
    public DateOnly Date { get; set; }
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Vacation { get; set; }
    public int Late { get; set; }

    public List<string> PresentNames { get; set; } = new();
    public List<string> AbsentNames { get; set; } = new();
    public List<string> VacationNames { get; set; } = new();
}
