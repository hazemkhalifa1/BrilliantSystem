namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class ItemNameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        /// <summary>Optional parent id — used by hierarchical lookups (product categories).</summary>
        public Guid? ParentCategoryId { get; set; }
    }
}
