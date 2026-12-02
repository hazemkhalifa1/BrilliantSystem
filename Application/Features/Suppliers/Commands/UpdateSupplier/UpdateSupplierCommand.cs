using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.UpdateSupplier
{
    public record UpdateSupplierCommand : IQuery<SupplierDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public PurchaseOrderType SupplierType { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public static Supplier ToEntity(UpdateSupplierCommand dto, ref Supplier entity)
        {
            entity.Id = dto.Id;
            entity.Name = dto.Name;
            entity.Email = dto.Email;
            entity.SupplierType = dto.SupplierType;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.Amount = dto.Amount;
            return entity;
        }
    }
}
