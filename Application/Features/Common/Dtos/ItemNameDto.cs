namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class ItemNameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid? ParentCategoryId { get; set; }
    }
}
