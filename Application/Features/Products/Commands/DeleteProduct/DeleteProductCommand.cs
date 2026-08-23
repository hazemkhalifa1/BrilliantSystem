using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Products.Commands;

public sealed class DeleteProductCommand : ICommand<Unit>
{
    public Guid Id { get; set; }
}
