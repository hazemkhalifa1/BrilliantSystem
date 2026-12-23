namespace BrilliantSystem.Web.Models;

public class SalesDataDto
{
    public Guid Id { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string FactoryType { get; set; } = string.Empty;
    public string FactoryName { get; set; } = string.Empty;
    public string FactoryStatus { get; set; } = string.Empty;
    public List<ContactPersonDto> ContactPeople { get; set; } = new();
    public List<ProjectFileDto> ProjectFiles { get; set; } = new();
    public string Question { get; set; } = string.Empty;
    public Guid? RequestId { get; set; }
}
