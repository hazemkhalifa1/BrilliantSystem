namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public class EmployeeWithMissingDocs
    {
        public string Name { get; set; } = string.Empty;
        public List<string> MissingDocs { get; set; } = new List<string>();
    }
}
