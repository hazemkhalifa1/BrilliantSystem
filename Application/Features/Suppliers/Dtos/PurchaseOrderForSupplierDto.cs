using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Suppliers.Dtos
{
    public class PurchaseOrderForSupplierDto
    {
        public Guid Id { get; set; }
        public int PurchaseOrderNum { get; set; }
        public decimal Amount { get; set; }
        public DateOnly ArrivedDate { get; set; }
        public PurchaseOrderStatus Status { get; set; }

        public static Expression<Func<PurchaseOrder, PurchaseOrderForSupplierDto>> ToDto =>
            p => new PurchaseOrderForSupplierDto
            {
                Id = p.Id,
                PurchaseOrderNum = p.PurchaseOrderNum,
                Amount = p.Amount,
                ArrivedDate = p.ArrivedDate,
                Status = p.Status,
            };
    }
}