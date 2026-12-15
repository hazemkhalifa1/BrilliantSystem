namespace BrilliantSystem.Web.Services;

public class EmployeesListState
{
    public int Page { get; set; } = 1;
    public string Search { get; set; } = string.Empty;
    public string ToDate { get; set; } = $"{DateTime.Now.Year}-{DateTime.Now.Month}-25";
    public string FromDate { get; set; } = DateTime.Parse($"{DateTime.Now.Year}-{DateTime.Now.Month}-25").AddMonths(-1).AddDays(1).ToString("yyyy-mm-dd");
    public string Status { get; set; } = string.Empty;
    public string DepartmentId { get; set; } = string.Empty;
    public bool? DocStatus { get; set; }
    public string SortBy { get; set; } = string.Empty;
    public bool SortDescending { get; set; }
    public bool HasState { get; set; }
}