using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class PurchaseOrderForSupplierDto
    {
        public Guid Id { get; set; }
        public int PurchaseOrderNum { get; set; }
        public decimal Amount { get; set; }
        public DateOnly ArrivedDate { get; set; }
        public PurchaseOrderStatus Status { get; set; }
    }
}