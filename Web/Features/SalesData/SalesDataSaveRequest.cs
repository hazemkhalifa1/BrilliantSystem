namespace BrilliantSystem.Web.Models;

public class SalesDataSaveRequest
{
    public string Location { get; set; } = string.Empty;
    public string FactoryType { get; set; } = string.Empty;
    public string FactoryName { get; set; } = string.Empty;
    public string FactoryStatus { get; set; } = string.Empty;
    public string AdminName { get; set; } = string.Empty;
    public string AdminPhoneNum { get; set; } = string.Empty;
    public string AdminJob { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
}
