using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Commands.CreateManufacturingOrderRequest
{
    public class CreateManufacturingOrderRequestCommandHandler : ICommandHandler<CreateManufacturingOrderRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateManufacturingOrderRequestCommandHandler> _logger;


        public CreateManufacturingOrderRequestCommandHandler(IRequestService requestService, ILogger<CreateManufacturingOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CreateManufacturingOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.ManufacturingRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError("No workflow configured for Manufacturing Requests.");
                    throw new KeyNotFoundException("No workflow configured for Manufacturing Requests.");
                }

                var bomList = await _unitOfWork.Repository<BOMList>().Query(r => r.Id == request.BOMListId).Include(r => r.FinalProduct).FirstOrDefaultAsync(cancellationToken);

                if (bomList is null)
                {
                    _logger.LogError($"BOM List with ID {request.BOMListId} not found.");
                    throw new KeyNotFoundException($"BOM List with ID {request.BOMListId} not found.");
                }


                var requestId = await _requestService.AddRequestAsync(request.EmployeeId,
                                                                      workflow.Id,
                                                                      RequestType.ManufacturingRequest,
                                                                      $"Request to create manufacturing order for {request.Quantity} units of BOM {bomList.FinalProduct.Name} with notes: {request.Notes}",
                                                                      cancellationToken);

                var order = new ManufacturingOrder
                {
                    BOMListId = bomList.Id,
                    Quantity = request.Quantity,
                    PlannedDate = request.PlannedDate,
                    Notes = request.Notes,
                    Status = ManufacturingOrderStatus.Planned,
                    RequestId = requestId
                };

                await _unitOfWork.Repository<ManufacturingOrder>().AddAsync(order, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while creating manufacturing order request.");
                return false;
            }
        }
    }
}