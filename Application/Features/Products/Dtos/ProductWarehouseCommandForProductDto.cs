namespace BrilliantSystem.Application.Features.Products.Dtos
{
    public record ProductWarehouseCommandForProductDto
    {
        public Guid WarehouseId { get; set; }
        public decimal Stock { get; set; }
    }
}
