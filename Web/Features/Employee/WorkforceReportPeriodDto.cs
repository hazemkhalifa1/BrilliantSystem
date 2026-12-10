namespace BrilliantSystem.Web.Models;

public class WorkforceReportPeriodDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Total { get; set; }
    public int Active { get; set; }
    public int NewHires { get; set; }
    public int Left { get; set; }
    public bool IsYear => Month == 0;
}
