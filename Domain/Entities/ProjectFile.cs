namespace BrilliantSystem.Domain.Entities
{
    public class ProjectFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
    }
}