using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class PurchaseOrderForSupplierDto
    {
        public Guid Id { get; set; }
        public DateOnly ArrivedDate { get; set; }

        public static Func<PurchaseOrder, PurchaseOrderForSupplierDto> ToDto =>
            p => new PurchaseOrderForSupplierDto
            {
                Id = p.Id,
                ArrivedDate = p.ArrivedDate,
            };
    }
}