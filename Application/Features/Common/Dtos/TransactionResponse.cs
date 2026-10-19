using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class TransactionDto
    {
        public string Id { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public decimal Quantity { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Description { get; set; }

        public static TransactionDto MapToResponse(InventoryTransactions transaction) => new()
        {
            Id = transaction.Id.ToString(),
            WarehouseName = transaction.Warehouse.Name,
            Date = transaction.DateOfTransaction,
            Quantity = transaction.Quantity,
            TransactionType = transaction.TransactionType.ToString(),
            Description = transaction.Description
        };
    }
}
