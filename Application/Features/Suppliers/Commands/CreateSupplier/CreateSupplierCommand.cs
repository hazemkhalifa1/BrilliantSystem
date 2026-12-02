using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.CreateSupplier
{
    public record CreateSupplierCommand : IQuery<SupplierDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public PurchaseOrderType SupplierType { get; set; }
        public decimal Amount { get; set; }

        public static Supplier ToEntity(CreateSupplierCommand dto)
        => new Supplier
        {
            SupplierType = dto.SupplierType,
            Name = dto.Name,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Amount = dto.Amount,
        };
    }
}
