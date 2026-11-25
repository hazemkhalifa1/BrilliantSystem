namespace BrilliantSystem.Web.Models;

public class SalesDataDto
{
    public Guid Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string FactoryType { get; set; } = string.Empty;
    public string FactoryName { get; set; } = string.Empty;
    public string FactoryStatus { get; set; } = string.Empty;
    public string AdminName { get; set; } = string.Empty;
    public string AdminPhoneNum { get; set; } = string.Empty;
    public string AdminJob { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public Guid? RequestId { get; set; }
}
