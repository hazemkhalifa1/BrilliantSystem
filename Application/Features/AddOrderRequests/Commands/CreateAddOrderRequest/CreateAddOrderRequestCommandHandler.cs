using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Commands.CreateAddOrderRequest
{
    public class CreateAddOrderRequestCommandHandler : ICommandHandler<CreateAddOrderRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateAddOrderRequestCommandHandler> _logger;

        private readonly ISequenceService _sequenceService;

        public CreateAddOrderRequestCommandHandler(IRequestService requestService, ILogger<CreateAddOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork, ISequenceService sequenceService)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(CreateAddOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.AddOrderRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError("No workflow configured for Add Order Requests.");
                    throw new KeyNotFoundException("No workflow configured for Add Order Requests.");
                }

                var requestId = await _requestService.AddRequestAsync(request.EmployeeId, RequestType.AddOrderRequest, request.Description, cancellationToken);

                var addOrder = new AddOrder
                {
                    ArrivedDate = request.ArrivedDate,
                    RequestId = requestId,
                    OrderItems = request.AddOrderItemDtos.Select(item => new AddOrderItem
                    {
                        ProductId = item.ProductId,
                        WarehouseId = item.WarehouseId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                addOrder.AddOrderNum = await _sequenceService.NextAsync(ISequenceService.AddOrder, cancellationToken);

                await _unitOfWork.Repository<AddOrder>().AddAsync(addOrder, cancellationToken);

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                await trans.CommitAsync(cancellationToken);
                if (result <= 0)
                {
                    _logger.LogError("Failed to create add order request.");
                    throw new Exception("Failed to create add order request.");
                }
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while creating add order request.");
                return false;
            }
        }
    }
}
