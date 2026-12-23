namespace BrilliantSystem.Web.Models;

public class SalesDataSaveRequest
{
    public string Location { get; set; } = string.Empty;
    public string FactoryType { get; set; } = string.Empty;
    public string FactoryName { get; set; } = string.Empty;
    public string FactoryStatus { get; set; } = string.Empty;
    public List<ContactPersonDto> ContactPeople { get; set; } = new();
    public string Question { get; set; } = string.Empty;
}
