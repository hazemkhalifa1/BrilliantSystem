using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class PurchaseOrderForSupplierDto
    {
        public Guid Id { get; set; }
        public DateOnly ArrivedDate { get; set; }

        public static Expression<Func<PurchaseOrder, PurchaseOrderForSupplierDto>> ToDto =>
            p => new PurchaseOrderForSupplierDto
            {
                Id = p.Id,
                ArrivedDate = p.ArrivedDate,
            };
    }
}