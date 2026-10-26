namespace BrilliantSystem.Application.Features.Projects.Dtos
{
    /// <summary>
    /// Lightweight project lookup (GET api/Projects/names).
    /// ProjectNum is needed to build the sheet offer code.
    /// </summary>
    public class ProjectNameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProjectNum { get; set; }
    }
}
