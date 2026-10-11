using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ManufacturingOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrders.Commands.UpdateManufacturingOrder
{
    public class UpdateManufacturingOrderCommandHandler : ICommandHandler<UpdateManufacturingOrderCommand, ManufacturingOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateManufacturingOrderCommandHandler> _logger;

        public UpdateManufacturingOrderCommandHandler(ILogger<UpdateManufacturingOrderCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ManufacturingOrderDto> Handle(UpdateManufacturingOrderCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var oldEntity = await _unitOfWork.Repository<ManufacturingOrder>()
                    .Query(m => m.Id == request.Id)
                    .FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (oldEntity is null)
                {
                    _logger.LogError("ManufacturingOrder With Id {Id} Not Found", request.Id);
                    throw new NotFoundException("ManufacturingOrder is not found");
                }

                // A finished or cancelled order is history - editing it would
                // desync it from the AddOrder that Finish already produced.
                if (oldEntity.Status != Domain.Enums.ManufacturingOrderStatus.Planned)
                {
                    _logger.LogError("ManufacturingOrder {Id} is {Status} and can no longer be edited", request.Id, oldEntity.Status);
                    throw new InvalidOperationException("Only a planned manufacturing order can be edited.");
                }

                oldEntity.BOMListId = request.BOMListId;
                oldEntity.Quantity = request.Quantity;
                oldEntity.PlannedDate = request.PlannedDate;
                oldEntity.Notes = request.Notes;

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result <= 0)
                {
                    _logger.LogError("Filed to Update ManufacturingOrder");
                    throw new Exception("Filed to Update ManufacturingOrder");
                }

                await trans.CommitAsync(cancellationToken);

                return ManufacturingOrderDto.ToDto.Compile()(oldEntity);
            }
            catch
            {
                await trans.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}