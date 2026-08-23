using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.DeleteSupplier
{
    public record DeleteSupplierCommand(Guid Id) : IQuery<bool>;
}
