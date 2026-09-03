namespace BrilliantSystem.Domain.Entities
{
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<ProductWarehouse> ProductWarehouses { get; set; } = new List<ProductWarehouse>();
        public List<InventoryTransactions> Transactions { get; set; } = new List<InventoryTransactions>();

    }
}
