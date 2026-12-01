namespace BrilliantSystem.Web.Services;

public class EmployeesListState
{
    public int Page { get; set; } = 1;
    public string Search { get; set; } = string.Empty;
    public string FromDate { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DepartmentId { get; set; } = string.Empty;
    public bool HasState { get; set; }
}