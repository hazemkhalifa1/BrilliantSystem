using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class DeleteWarehouseCommandHandler : ICommandHandler<DeleteWarehouseCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private ILogger<DeleteWarehouseCommandHandler> _logger;

    public DeleteWarehouseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Warehouse), request.Id);

        _unitOfWork.Repository<Warehouse>().Delete(warehouse);
        var result = await _unitOfWork.CompleteAsync(cancellationToken);

        if (result <= 0)
        {
            _logger.LogError("Failed to create brand");
            throw new Exception("Failed to create brand");
        }

        return Unit.Value;
    }
}
