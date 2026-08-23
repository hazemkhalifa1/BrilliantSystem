namespace BrilliantSystem.Application.Features.Warehouses.Dtos
{
    public class ProductWarehouseCommandForWarehouseDto
    {
        public Guid ProductId { get; set; }
        public decimal Stock { get; set; }
    }
}
