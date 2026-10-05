namespace BrilliantSystem.Domain.Entities
{
    public class BOMListItem
    {
        public Guid BOMListId { get; set; }
        public Guid ComponentProductId { get; set; }
        public decimal Quantity { get; set; }
        public BOMList BOMList { get; set; } = null!;
        public Product ComponentProduct { get; set; } = null!;
    }
}