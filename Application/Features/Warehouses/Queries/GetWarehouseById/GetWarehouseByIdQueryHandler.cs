using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Warehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Warehouses.Queries;

public sealed class GetWarehouseByIdQueryHandler : IQueryHandler<GetWarehouseByIdQuery, WarehouseDetailsDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetWarehouseByIdQueryHandler> _logger;

    public GetWarehouseByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetWarehouseByIdQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<WarehouseDetailsDto> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await _unitOfWork.Repository<Warehouse>()
                .Query(w => w.Id == request.Id)
                .Include(w => w.ProductWarehouses)
                .AsNoTracking()
                .Select(WarehouseDetailsDto.MapToResponse)
                .FirstOrDefaultAsync(cancellationToken);
        if (warehouse == null)
        {
            _logger.LogError("the Warehouse with id {Id} is not found", request.Id);
            throw new NotFoundException($"the Warehouse with id {request.Id} is not found");
        }

        return warehouse;
    }
}
