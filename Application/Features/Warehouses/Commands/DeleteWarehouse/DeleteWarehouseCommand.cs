using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class DeleteWarehouseCommand : ICommand<Unit>
{
    public Guid Id { get; set; }
}
